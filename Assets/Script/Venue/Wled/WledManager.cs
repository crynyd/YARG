using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using YARG.Core.Chart;
using YARG.Core.Extensions;
using YARG.Core.Logging;
using YARG.Gameplay;
using YARG.Helpers.Extensions;
using YARG.Settings;
using Random = UnityEngine.Random;

namespace YARG.Venue.VenueWled
{
    public partial class WledManager : GameplayBehaviour
    {
        [SerializeField]
        private GameObject _venue;

        private List<WledEvent>  _wledTriggers;
        private int              _currentPresetIndex;

        private string _songEffectIp;

        protected override void OnChartLoaded(SongChart chart)
        {
            YargLogger.LogDebug("Loaded the dang WledChart!!");
            _wledTriggers = chart.VenueTrack.Wled;

            var settings = SettingsManager.Settings;
            _songEffectIp = settings.WledSongEffectIP.Value;

            YargLogger.LogDebug($"[WLED] Loaded settings: SongEffect={_songEffectIp}");
        }

        private void Update()
        {
            if (_currentPresetIndex < _wledTriggers.Count &&
                _wledTriggers[_currentPresetIndex].Time <= GameManager.VisualTime)
            {
                var evt = _wledTriggers[_currentPresetIndex];
                _currentPresetIndex++;

                YargLogger.LogFormatDebug("Triggering WLED preset preset={0} at time={1:F3}", evt.Preset, evt.Time);

                if (!string.IsNullOrEmpty(_songEffectIp))
                {
                    StartCoroutine(TriggerPreset(evt.Preset));
                }
            }
        }

        private IEnumerator TriggerPreset(string preset)
        {
            var url = $"http://{_songEffectIp}/json/state";
            var json = $"{{\"ps\":{preset}}}";

            using var request = new UnityWebRequest(url, "POST");
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (request.result != UnityWebRequest.Result.Success)
#else
            if (request.isNetworkError || request.isHttpError)
#endif
            {
                Debug.LogWarning($"[WLED] Failed to trigger preset {preset} on {_songEffectIp}: {request.error}");
            }
            else
            {
                Debug.Log($"[WLED] Successfully triggered preset {preset} on {_songEffectIp}");
            }
        }
    }
}
