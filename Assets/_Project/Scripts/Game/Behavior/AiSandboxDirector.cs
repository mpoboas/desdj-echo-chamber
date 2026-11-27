using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// Development only (scene AiSandbox): plays the v1 simulation without any UI so the neighbours can be watched.
    /// Publishes every post of a turn as Normal right away, closes reports and days, and restarts at the end.
    /// All timings come from TuningData (simLength, deliveries), nothing is set here.
    /// </summary>
    public class AiSandboxDirector : MonoBehaviour
    {
        private readonly List<KeyValuePair<PostData, DecisionMode>> decisions = new List<KeyValuePair<PostData, DecisionMode>>();

        private void Start()
        {
            GameManager.Instance.Sim.StartGame();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            var sim = gm != null ? gm.Sim : null;
            if (sim == null) return;
            switch (sim.Phase)
            {
                case GamePhase.Intro:
                    sim.StartGame();
                    break;
                case GamePhase.Decide:
                    decisions.Clear();
                    foreach (var post in sim.TurnPosts) decisions.Add(new KeyValuePair<PostData, DecisionMode>(post, DecisionMode.Normal));
                    sim.Publish(decisions);
                    break;
                case GamePhase.Report:
                    sim.ContinueAfterReport();
                    break;
                case GamePhase.DayEnd:
                    sim.BeginNextDay();
                    break;
                case GamePhase.End:
                    gm.CreateSimulation();
                    gm.Sim.StartGame();
                    break;
            }
        }
    }
}
