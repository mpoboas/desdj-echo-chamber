import * as THREE from 'three'
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js'
import { clone as cloneSkinned } from 'three/addons/utils/SkeletonUtils.js'
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js'

// Live 3D model of the game's street for the hero. The block (street.glb) and the sign texts come from the
// Unity scene (Echo Chamber/Export Website Diorama); neighbours and cars are animated here.
// Unity -> glTF mirrors X, so a Unity point (x, y, z) is (-x, y, z) here.

const BASE = '/diorama'
const FPS = 30 // a slow diorama: 30 fps is plenty and halves the work on 60/120 Hz screens
const EDGE = 7.0 // the block is cut at x = ±7: cars drive in and out through the cut
const U = (x, y, z) => new THREE.Vector3(-x, y, z)

// Neighbours walk the square and the shop pavement, and cross at the two zebras (Unity coords).
const ZONES = {
  square: { x: [-3.5, 3.5], z: [-11.15, -8.75] },
  shops: { x: [-6.2, 6.2], z: [-14.0, -13.75] },
}
const ZEBRAS = [2.9, -2.9]
const ZEBRA_Z = { square: -11.55, shops: -13.55 }
const FOUNTAIN = { x: 0, z: -9.93, r: 0.8 }
const PEOPLE = ['male', 'cyborg-female', 'skater-male', 'skater-female', 'survivor-male', 'survivor-female']
const CARS = [
  ['taxi', 0.9], ['sedan', 0.9], ['van', 0.9], ['hatchback', 0.9], ['delivery-truck', 1.15],
]
const LANES = [
  { z: -12.11, dir: 1 },
  { z: -12.95, dir: -1 },
]

const rand = (a, b) => a + Math.random() * (b - a)
const pick = (arr) => arr[Math.floor(Math.random() * arr.length)]

/* ---------- procedural pose, ported from the game's RigPose ---------- */
const BONES = ['LeftArm', 'RightArm', 'LeftUpLeg', 'RightUpLeg', 'Neck']
const SIGN_X = 1
const SIGN_Z = 1

function makeRig(root) {
  root.updateMatrixWorld(true)
  const rootInv = root.getWorldQuaternion(new THREE.Quaternion()).invert()
  const bones = {}
  root.traverse((o) => {
    if (!o.isBone || !BONES.includes(o.name) || bones[o.name]) return
    const parentRel = rootInv.clone().multiply(o.parent.getWorldQuaternion(new THREE.Quaternion()))
    const inv = parentRel.invert()
    bones[o.name] = {
      bone: o,
      base: o.quaternion.clone(),
      ax: new THREE.Vector3(1, 0, 0).applyQuaternion(inv),
      az: new THREE.Vector3(0, 0, 1).applyQuaternion(inv),
    }
  })
  const q = new THREE.Quaternion()
  const turn = (name, z, angle) => {
    const b = bones[name]
    if (!b || !angle) return
    q.setFromAxisAngle(z ? b.az : b.ax, angle * (z ? SIGN_Z : SIGN_X))
    b.bone.quaternion.premultiply(q)
  }
  return (mode, time, bob) => {
    for (const b of Object.values(bones)) b.bone.quaternion.copy(b.base)
    let arm = 1.2 + Math.sin(time / 0.9 + bob) * 0.04
    const phone = mode === 'phone' || mode === 'walkPhone'
    if (phone) arm = 1.45
    let swing = 0, leg = 0, neck = 0
    const t = time * 8.5 + bob
    if (mode === 'walk') { leg = Math.sin(t) * 0.5; swing = Math.sin(t) * 0.35 }
    if (mode === 'walkPhone') { neck = 0.8; leg = Math.sin(t) * 0.35 }
    if (mode === 'phone') neck = 0.7
    if (mode === 'chat') neck = Math.max(0, Math.sin(time / 0.45 + bob)) * 0.22
    turn('LeftArm', true, -arm)
    turn('RightArm', true, arm)
    turn('LeftArm', false, -swing)
    turn('RightArm', false, swing)
    if (phone) { turn('RightArm', false, -1.15); turn('LeftArm', false, -1.15) }
    if (mode === 'wave') turn('RightArm', true, -2.1 + Math.sin(time / 0.15 + bob) * 0.35)
    turn('LeftUpLeg', false, leg)
    turn('RightUpLeg', false, -leg)
    turn('Neck', false, neck)
  }
}

/* ---------- helpers ---------- */
function fitScale(obj, size, axis = 'y') {
  const box = new THREE.Box3().setFromObject(obj)
  const s = box.getSize(new THREE.Vector3())
  const len = axis === 'y' ? s.y : Math.max(s.x, s.z)
  obj.scale.multiplyScalar(size / len)
}

function signMesh(s) {
  const canvas = document.createElement('canvas')
  const ratio = s.w / s.h
  canvas.height = 96
  canvas.width = Math.round(96 * ratio)
  const ctx = canvas.getContext('2d')
  ctx.fillStyle = s.fg
  let size = 54
  ctx.font = `700 ${size}px "Familjen Grotesk", sans-serif`
  while (ctx.measureText(s.text).width > canvas.width * 0.9 && size > 10) ctx.font = `700 ${--size}px "Familjen Grotesk", sans-serif`
  ctx.textAlign = 'center'
  ctx.textBaseline = 'middle'
  ctx.fillText(s.text, canvas.width / 2, canvas.height / 2 + 2)
  const tex = new THREE.CanvasTexture(canvas)
  tex.colorSpace = THREE.SRGBColorSpace
  tex.anisotropy = 4
  const mesh = new THREE.Mesh(
    new THREE.PlaneGeometry(s.w, s.h),
    new THREE.MeshBasicMaterial({ map: tex, transparent: true, depthWrite: false }),
  )
  const n = U(...s.normal).normalize()
  mesh.position.copy(U(...s.pos)).addScaledVector(n, 0.012)
  mesh.lookAt(mesh.position.clone().add(n))
  return mesh
}

function pointInZone(zone) {
  const z = ZONES[zone]
  for (let i = 0; i < 20; i++) {
    const p = { x: rand(...z.x), z: rand(...z.z) }
    if (Math.hypot(p.x - FOUNTAIN.x, p.z - FOUNTAIN.z) > FOUNTAIN.r + 0.2) return p
  }
  return { x: z.x[0], z: z.z[0] }
}

function segmentHitsFountain(a, b) {
  const dx = b.x - a.x, dz = b.z - a.z
  const t = Math.max(0, Math.min(1, ((FOUNTAIN.x - a.x) * dx + (FOUNTAIN.z - a.z) * dz) / (dx * dx + dz * dz || 1)))
  return Math.hypot(a.x + dx * t - FOUNTAIN.x, a.z + dz * t - FOUNTAIN.z) < FOUNTAIN.r
}

// Bakes the static block into one mesh per material: ~200 draw calls become a handful.
function mergeStatic(root) {
  root.updateMatrixWorld(true)
  const groups = new Map()
  root.traverse((o) => {
    if (!o.isMesh) return
    let g = o.geometry.index ? o.geometry.toNonIndexed() : o.geometry.clone()
    g.applyMatrix4(o.matrixWorld)
    if (o.matrixWorld.determinant() < 0) {
      // mirrored node: flip the triangle winding so faces still point out
      for (const attr of Object.values(g.attributes)) {
        const a = attr.array, n = attr.itemSize
        for (let i = 0; i < a.length; i += 3 * n)
          for (let k = 0; k < n; k++) [a[i + k], a[i + 2 * n + k]] = [a[i + 2 * n + k], a[i + k]]
      }
    }
    const key = o.material.uuid + '|' + Object.keys(g.attributes).sort().join(',')
    if (!groups.has(key)) groups.set(key, { material: o.material, geos: [] })
    groups.get(key).geos.push(g)
  })
  const merged = new THREE.Group()
  for (const { material, geos } of groups.values()) {
    const mesh = new THREE.Mesh(mergeGeometries(geos), material)
    mesh.castShadow = mesh.receiveShadow = true
    mesh.matrixAutoUpdate = false
    merged.add(mesh)
  }
  return merged
}

// Moving things get a soft blob instead of a real shadow, so the shadow map never has to be redrawn.
const blobTexture = (() => {
  const c = document.createElement('canvas')
  c.width = c.height = 64
  const ctx = c.getContext('2d')
  const g = ctx.createRadialGradient(32, 32, 0, 32, 32, 32)
  g.addColorStop(0, 'rgba(0,0,0,0.45)')
  g.addColorStop(1, 'rgba(0,0,0,0)')
  ctx.fillStyle = g
  ctx.fillRect(0, 0, 64, 64)
  return new THREE.CanvasTexture(c)
})()
function addBlob(obj, w, l) {
  const blob = new THREE.Mesh(
    new THREE.PlaneGeometry(1, 1),
    new THREE.MeshBasicMaterial({ map: blobTexture, transparent: true, depthWrite: false }),
  )
  blob.rotation.x = -Math.PI / 2
  blob.scale.set(w, l, 1)
  blob.position.y = 0.015 / obj.scale.y
  obj.add(blob)
  return blob
}

/* ---------- neighbours ---------- */
class Walker {
  constructor(model, zone, ground) {
    this.obj = model
    this.zone = zone
    this.ground = ground
    this.pose = makeRig(model)
    this.bob = rand(0, 10)
    this.path = []
    const p = pointInZone(zone)
    this.pos = { ...p }
    this.wait = rand(0, 4)
    this.mode = Math.random() < 0.4 ? 'phone' : 'idle'
    this.speed = rand(0.55, 0.75)
    this.heading = rand(0, Math.PI * 2)
    this.place()
  }

  plan() {
    const cross = Math.random() < 0.25
    let target
    if (cross) {
      const zx = pick(ZEBRAS) + rand(-0.15, 0.15)
      const other = this.zone === 'square' ? 'shops' : 'square'
      this.path = [{ x: zx, z: ZEBRA_Z[this.zone] }, { x: zx, z: ZEBRA_Z[other] }]
      this.zone = other
      target = pointInZone(other)
    } else {
      do target = pointInZone(this.zone)
      while (segmentHitsFountain(this.pos, target))
      this.path = []
    }
    this.path.push(target)
    this.walkMode = Math.random() < 0.3 ? 'walkPhone' : 'walk'
  }

  update(dt, time) {
    if (this.path.length === 0) {
      this.wait -= dt
      if (this.wait <= 0) this.plan()
      this.pose(this.mode, time, this.bob)
      return
    }
    const target = this.path[0]
    const dx = target.x - this.pos.x, dz = target.z - this.pos.z
    const dist = Math.hypot(dx, dz)
    const step = this.speed * (this.walkMode === 'walkPhone' ? 0.75 : 1) * dt
    if (dist <= step) {
      this.pos = { ...target }
      this.path.shift()
      if (this.path.length === 0) {
        this.wait = rand(2.5, 7)
        const r = Math.random()
        this.mode = r < 0.45 ? 'phone' : r < 0.6 ? 'wave' : r < 0.8 ? 'chat' : 'idle'
      }
    } else {
      this.pos.x += (dx / dist) * step
      this.pos.z += (dz / dist) * step
      // Unity heading -> mirrored X here
      const want = Math.atan2(-dx, dz)
      let d = want - this.heading
      d = Math.atan2(Math.sin(d), Math.cos(d))
      this.heading += d * Math.min(1, dt * 8)
    }
    this.pose(this.path.length ? this.walkMode : this.mode, time, this.bob)
    this.place()
  }

  place() {
    this.obj.position.copy(U(this.pos.x, this.ground(this.pos.z), this.pos.z))
    this.obj.rotation.y = this.heading
  }
}

/* ---------- cars ---------- */
class Car {
  constructor(model, lane, x) {
    this.obj = model
    this.lane = lane
    this.x = x
    this.speed = rand(1.3, 2.0)
    this.wheels = []
    model.traverse((o) => o.name.startsWith('wheel') && this.wheels.push(o))
    model.updateMatrixWorld(true)
    // Kenney wheels have their pivot at the car origin: move it to the wheel centre so they spin in place
    for (const w of this.wheels) {
      const box = new THREE.Box3().setFromObject(w)
      const centre = w.parent.worldToLocal(box.getCenter(new THREE.Vector3()))
      const shift = centre.clone().sub(w.position)
      const local = shift.clone().applyQuaternion(w.quaternion.clone().invert()).divide(w.scale)
      w.traverse((m) => m.isMesh && m.geometry.translate(-local.x, -local.y, -local.z))
      w.position.copy(centre)
    }
    model.rotation.y = lane.dir > 0 ? Math.PI / 2 : -Math.PI / 2
  }

  update(dt, cars) {
    let v = this.speed * dt
    for (const o of cars) {
      if (o === this || o.lane !== this.lane) continue
      const gap = (o.x - this.x) * this.lane.dir
      if (gap > 0 && gap < 1.4) v = Math.min(v, Math.max(0, gap - 1.2))
    }
    this.x += this.lane.dir * v
    const limit = EDGE + 0.8
    if (this.x * this.lane.dir > limit) this.x = -this.lane.dir * (limit + rand(0, 3))
    for (const w of this.wheels) w.rotation.x += v * 4
    this.obj.position.x = this.x
  }
}

/* ---------- scene ---------- */
export async function mountDiorama(container, { onReady } = {}) {
  const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches
  const dpr = Math.min(window.devicePixelRatio, 1.5)
  // low-power keeps laptops on the integrated GPU; MSAA only where the screen isn't already dense
  const renderer = new THREE.WebGLRenderer({ antialias: window.devicePixelRatio < 1.5, alpha: true, powerPreference: 'low-power' })
  renderer.setPixelRatio(dpr)
  renderer.outputColorSpace = THREE.SRGBColorSpace
  renderer.shadowMap.enabled = true
  renderer.shadowMap.type = THREE.PCFShadowMap
  renderer.shadowMap.autoUpdate = false // static shadows: drawn once, see below
  renderer.localClippingEnabled = true
  renderer.domElement.className = 'absolute inset-0 h-full w-full opacity-0 transition-opacity duration-1000'
  container.appendChild(renderer.domElement)

  const scene = new THREE.Scene()
  scene.add(new THREE.HemisphereLight(0xdff1ff, 0x52707a, 1.6))
  const sun = new THREE.DirectionalLight(0xfff1dc, 2.6)
  sun.position.set(6, 24.6, 16.2)
  sun.target.position.set(0, -1, -12.5)
  sun.castShadow = true
  sun.shadow.mapSize.set(2048, 2048)
  sun.shadow.bias = -0.0005
  sun.shadow.normalBias = 0.02
  Object.assign(sun.shadow.camera, { left: -11, right: 11, top: 11, bottom: -11, near: 1, far: 70 })
  scene.add(sun, sun.target)

  const target = U(0.2, -0.45, -12.3)
  const offset = U(18.36, 20, 29.38) // camera offset from the target, as in the hero render
  const camera = new THREE.PerspectiveCamera(17.5, 1, 1, 200)

  const loader = new GLTFLoader()
  const load = (url) => loader.loadAsync(url).then((g) => g.scene)
  const [street, signs, people, cars] = await Promise.all([
    load(`${BASE}/street.glb`),
    fetch(`${BASE}/signs.json`).then((r) => r.json()),
    Promise.all(PEOPLE.map((p) => load(`${BASE}/people/${p}.glb`))),
    Promise.all(CARS.map(([c]) => load(`${BASE}/cars/${c}.glb`))),
  ])

  const block = mergeStatic(street)
  scene.add(block)
  await document.fonts.load('700 40px "Familjen Grotesk"')
  for (const s of signs) scene.add(signMesh(s))

  // ground height under a Unity z (square, road or pavement), measured once from the model
  const ray = new THREE.Raycaster()
  const groundAt = (x, z) => {
    ray.set(U(x, 5, z), new THREE.Vector3(0, -1, 0))
    const hit = ray.intersectObject(block, true).find((h) => h.point.y < 0)
    return hit ? hit.point.y : -1
  }
  const samples = []
  for (let z = -14.2; z <= -8.6; z += 0.1) samples.push([z, groundAt(-1.4, z)])
  const ground = (z) => {
    const i = Math.max(0, Math.min(samples.length - 1, Math.round((z + 14.2) / 0.1)))
    return samples[i][1]
  }

  // neighbours: 10 of them, half on the square, half by the shops
  const walkers = []
  for (let i = 0; i < 10; i++) {
    const m = cloneSkinned(people[i % people.length])
    fitScale(m, 0.66)
    m.traverse((o) => {
      if (o.isMesh) o.frustumCulled = false
    })
    addBlob(m, 0.4 / m.scale.x, 0.4 / m.scale.x)
    scene.add(m)
    walkers.push(new Walker(m, i < 6 ? 'square' : 'shops', ground))
  }

  // cars, clipped at the edges of the block
  const clip = [new THREE.Plane(new THREE.Vector3(-1, 0, 0), EDGE), new THREE.Plane(new THREE.Vector3(1, 0, 0), EDGE)]
  const carObjs = []
  cars.forEach((model, i) => {
    const [, len] = CARS[i]
    fitScale(model, len, 'xz')
    model.traverse((o) => {
      if (!o.isMesh) return
      o.material = o.material.clone()
      o.material.clippingPlanes = clip
    })
    const lane = LANES[i % 2]
    const roadY = groundAt(0, lane.z)
    model.position.set(0, roadY, lane.z)
    const blob = addBlob(model, 0.55 / model.scale.x, len * 1.15 / model.scale.x)
    blob.material.clippingPlanes = clip
    scene.add(model)
    carObjs.push(new Car(model, lane, -EDGE + i * 3.2))
  })

  // camera: gentle sway, follows the pointer a little
  const pointer = { x: 0, y: 0 }
  const onPointer = (e) => {
    pointer.x = (e.clientX / window.innerWidth) * 2 - 1
    pointer.y = (e.clientY / window.innerHeight) * 2 - 1
  }
  window.addEventListener('pointermove', onPointer, { passive: true })
  const look = { x: 0, y: 0 }
  const placeCamera = (time) => {
    look.x += (pointer.x - look.x) * 0.04
    look.y += (pointer.y - look.y) * 0.04
    const yaw = look.x * 0.07 + (reduced ? 0 : Math.sin(time * 0.12) * 0.04)
    const o = offset.clone().applyAxisAngle(new THREE.Vector3(0, 1, 0), yaw)
    o.y += look.y * -1.5
    // phones: closer, the square fills the frame and the ends of the block are cropped
    const fit = narrow ? 0.56 : 0.72
    camera.position.copy(target).addScaledVector(o, fit)
    camera.lookAt(target)
  }

  let narrow = false
  const resize = () => {
    const { clientWidth: w, clientHeight: h } = container
    if (!w || !h) return
    narrow = w < 640
    renderer.setSize(w, h, false)
    camera.aspect = w / h
    camera.updateProjectionMatrix()
  }
  new ResizeObserver(resize).observe(container)
  resize()

  let visible = true
  new IntersectionObserver(([e]) => (visible = e.isIntersecting)).observe(container)

  const clock = new THREE.Clock()
  let acc = 0
  const frame = () => {
    acc += clock.getDelta()
    if (acc < 1 / FPS - 0.002) return
    const dt = Math.min(acc, 0.1)
    acc = 0
    const time = clock.elapsedTime
    if (visible && !document.hidden) {
      if (!reduced) {
        for (const w of walkers) w.update(dt, time)
        for (const c of carObjs) c.update(dt, carObjs)
      }
      placeCamera(time)
      renderer.render(scene, camera)
    }
  }
  if (reduced) for (const w of walkers) w.pose(w.mode, 0, w.bob)
  placeCamera(0)
  renderer.shadowMap.needsUpdate = true // the only time the shadow map is drawn
  renderer.render(scene, camera)
  renderer.setAnimationLoop(frame)
  requestAnimationFrame(() => renderer.domElement.classList.remove('opacity-0'))
  onReady?.()
}
