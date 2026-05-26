using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Ochestrator
{
    public enum AppState
    {
        Idle,
        Logger_starting,
        Logging,
        Logger_Flushing,
    }
    public enum AppCmd
    {
        Idle,
        Log,
        Abort,
    }

    public struct KukaFrame
    {
        float X;
        float Y;
        float Z;
        float A;
        float B;    
        float C;
    }

    public struct RobotVariables
    {
        public string PanelName;
        public bool LogTcp;
        public KukaFrame laserTCP;
        public AppCmd Cmd;

    }
    internal class AppStateMachine
    {
        private AppState _state = AppState.Idle;
        private DateTime _stateStartTime;
        private const int STATE_TIMEOUT_MS = 5000; // example timeout for each state

        public void OnCycle(RobotVariables vars)
        {
            // Check for timeout in current state
            if (DateTime.UtcNow - _stateStartTime > TimeSpan.FromMilliseconds(STATE_TIMEOUT_MS))
            {
                HandleStateTimeout(_state);
            }

            switch (_state)
            {
                case AppState.Idle:
                    if (vars.)
                    {
                        TransitionTo(SessionState.StartingSession);
                    }
                    break;
                case SessionState.StartingSession:
                    if (!string.IsNullOrEmpty(vars.PanelName))
                    {
                        _currentPanelName = vars.PanelName;
                        TransitionTo(SessionState.Logging);
                    }
                    break;
                case SessionState.Logging:
                    // Enqueue points
                    if (vars.LaserTCP != null && vars.LogTCP != null)
                    {
                        EnqueuePoint(vars);
                    }
                    // Check for idle signal from robot
                    if (vars.RobotState == RobotStateEnum.IDLE)
                    {
                        TransitionTo(SessionState.Flushing);
                    }
                    break;
                case SessionState.Flushing:
                    // Drain queue, wait for empty
                    if (_queue.Count == 0 && AllPointsWritten())
                    {
                        TransitionTo(SessionState.Idle);
                    }
                    break;
            }
        }

        private void TransitionTo(SessionState newState)
        {
            _logger.LogInformation($"State transition: {_state} → {newState}");
            _state = newState;
            _stateStartTime = DateTime.UtcNow;
        }

        private const int STARTINGSESSION_TIMEOUT = 5000; // 5 sec to get PanelName
        private const int LOGGING_TIMEOUT = 30000; // 30 sec to get either LaserTCP or IDLE signal
        private const int FLUSHING_TIMEOUT = 10000; // 10 sec to drain queue

        private void HandleStateTimeout(AppState timedOutState)
        {
            _logger.LogError($"State timeout in {timedOutState}");

            // Log metrics
            _metrics.RecordTimeout(timedOutState);

            // Recovery attempt
            try
            {
                _c3Client.Reconnect();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Reconnect failed: {ex.Message}");
            }

            // Safe fallback: drain queue, return to Idle
            _queue.Clear();
            TransitionTo(SessionState.Idle);
        }
    }
}
