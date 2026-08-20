using DG.Tweening;
using FMODUnity;
using NaughtyAttributes;
using UnityEngine;
using Workshop.Scaffolding.Nature.Scripts.Audio;

namespace Workshop.Scaffolding.Nature.Scripts.Staff
{
    public class StaffController : MonoBehaviour
    {
        [SerializeField]
        [BoxGroup("Staff components")]
        private Light staffLight;

        [SerializeField]
        [BoxGroup("Staff components")]
        private Transform staffCrystal;

        [SerializeField]
        [BoxGroup("Staff components")]
        private Renderer staffCrystalRenderer;

        [SerializeField]
        [BoxGroup("Settings")]
        private float lightDecayDuration = 0.3f;

        [SerializeField]
        [BoxGroup("Settings")]
        private float maxScaleAnimation = 1f;

        [SerializeField]
        [BoxGroup("Settings")]
        private float scalePunchDuration = 0.4f;

        [SerializeField]
        [BoxGroup("Settings")]
        private EventReference timelineBeatEvent;


        private Vector3 _initialScale;
        private Tween   _lightTween;
        private Tween   _scaleTween;

        [SerializeField]
        [BoxGroup("Settings")]
        private Color colorOnMarkerA = Color.blue;

        [SerializeField]
        [BoxGroup("Settings")]
        private Color colorOnMarkerB = Color.red;

        [SerializeField]
        [BoxGroup("Settings")]
        private Color colorOnMarkerC = Color.green;

        [SerializeField]
        [BoxGroup("Settings")]
        private float colorTransitionDuration = 0.3f;

        private Color _initialColor;
        
        private Tween _colorTween;

        private Color _initialCrystalColor;
        private Tween _crystalColorTween;

        private void Awake()
        {
            _initialScale = staffCrystal.localScale;
            staffLight.intensity = 0f;
            _initialColor = staffLight.color;
            _initialCrystalColor = staffCrystalRenderer.material.color;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            TimelineBeatService.OnBeat += HandleBeat;
            TimelineBeatService.OnMarker += HandleMarker;
            TimelineBeatService.Start(timelineBeatEvent, transform.position);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            TimelineBeatService.Stop();
            TimelineBeatService.OnBeat -= HandleBeat;
            TimelineBeatService.OnMarker -= HandleMarker;

            // Don't leave a pulse mid-flight once the player walks away.
            _lightTween?.Kill();
            _scaleTween?.Kill();
            staffLight.intensity    = 0f;
            staffCrystal.localScale = _initialScale;
            _colorTween?.Kill();
            staffLight.color = _initialColor;
            _crystalColorTween?.Kill();
            staffCrystalRenderer.material.color = _initialCrystalColor;
        }

        private void HandleMarker(string markerName)
        {
            Color targetColor = markerName switch
            {
                "ColorBlue"  => colorOnMarkerA,
                "ColorRed"   => colorOnMarkerB,
                "ColorGreen" => colorOnMarkerC,
                _            => staffLight.color,
            };

            _colorTween?.Kill();
            _colorTween = staffLight.DOColor(targetColor, colorTransitionDuration);

            _crystalColorTween?.Kill();
            _crystalColorTween = staffCrystalRenderer.material.DOColor(targetColor, colorTransitionDuration);
        }

        private void HandleBeat(int bar, int beat)
        {
            if (bar == 0 && beat == 0) return;
            var maxIntensity = beat == 1 ? 15f : 5f;
            
            _lightTween?.Kill();
            staffLight.intensity = maxIntensity;
            _lightTween = staffLight.DOIntensity(0f, lightDecayDuration).SetEase(Ease.OutQuad);

            _scaleTween?.Kill();
            staffCrystal.localScale = _initialScale;
            _scaleTween = staffCrystal.DOPunchScale(Vector3.one * maxScaleAnimation, scalePunchDuration);
        }
    }
}
