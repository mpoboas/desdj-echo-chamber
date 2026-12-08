// Renders one line (or lines split by "|") of text onto a transparent 1920x1080 PNG, for the video edits.
// Usage: swift text_card.swift out.png "Text|Second line" font.ttf size [y-center 0..1] [hex color] [tracking]
import AppKit
import CoreText

let a = CommandLine.arguments
guard a.count >= 5 else { print("usage: out text font size [y] [color] [tracking]"); exit(1) }
let out = a[1], text = a[2], fontPath = a[3]
let size = CGFloat(Double(a[4]) ?? 64)
let yCenter = CGFloat(a.count > 5 ? Double(a[5]) ?? 0.5 : 0.5)
let hex = a.count > 6 ? a[6] : "FFFFFF"
let tracking = CGFloat(a.count > 7 ? Double(a[7]) ?? 0 : 0)
let W = 1920, H = 1080

var err: Unmanaged<CFError>?
CTFontManagerRegisterFontsForURL(URL(fileURLWithPath: fontPath) as CFURL, .process, &err)
let descs = CTFontManagerCreateFontDescriptorsFromURL(URL(fileURLWithPath: fontPath) as CFURL) as! [CTFontDescriptor]
let font = CTFontCreateWithFontDescriptor(descs[0], size, nil)

func color(_ h: String) -> CGColor {
    let v = UInt32(h, radix: 16) ?? 0xFFFFFF
    return CGColor(red: CGFloat((v >> 16) & 255) / 255, green: CGFloat((v >> 8) & 255) / 255, blue: CGFloat(v & 255) / 255, alpha: 1)
}

let ctx = CGContext(data: nil, width: W, height: H, bitsPerComponent: 8, bytesPerRow: 0,
                    space: CGColorSpace(name: CGColorSpace.sRGB)!, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
let lines = text.components(separatedBy: "|")
let lineH = size * 1.25
let total = lineH * CGFloat(lines.count)
var y = CGFloat(H) * (1 - yCenter) + total / 2 - size
ctx.setShadow(offset: CGSize(width: 0, height: -3), blur: 18, color: CGColor(gray: 0, alpha: 0.85))
for line in lines {
    let attrs: [NSAttributedString.Key: Any] = [
        NSAttributedString.Key(kCTFontAttributeName as String): font,
        NSAttributedString.Key(kCTForegroundColorAttributeName as String): color(hex),
        NSAttributedString.Key(kCTKernAttributeName as String): tracking,
    ]
    let ct = CTLineCreateWithAttributedString(NSAttributedString(string: line, attributes: attrs))
    let w = CTLineGetTypographicBounds(ct, nil, nil, nil)
    ctx.textPosition = CGPoint(x: (CGFloat(W) - CGFloat(w)) / 2, y: y)
    CTLineDraw(ct, ctx)
    y -= lineH
}
let img = ctx.makeImage()!
let rep = NSBitmapImageRep(cgImage: img)
try! rep.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: out))
