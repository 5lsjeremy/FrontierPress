#nullable enable

using UnityEngine;
using UnityEngine.UIElements;

namespace FrontierPress
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class FrontierPressStoryDesk : MonoBehaviour
    {
        private FrontierPressFirstStory _story = null!;

        private Label _status = null!;
        private Label _summary = null!;
        private Label _factCount = null!;
        private Button _bartenderButton = null!;
        private Button _stableButton = null!;

        private Button _stationButton = null!;
        private Button _processingProbeButton = null!;
        private Button _asymmetryProbeButton = null!;

        private void Awake()
        {
            _story =
                GetComponent<FrontierPressFirstStory>();

            BuildUi();
            Refresh();
        }

        private void BuildUi()
        {
            var root =
                GetComponent<UIDocument>()
                    .rootVisualElement;

            root.Clear();

            root.style.flexGrow = 1;
            root.style.backgroundColor =
                new Color(0.10f, 0.075f, 0.045f);

            var page =
                new VisualElement();

            page.style.flexGrow = 1;
            page.style.paddingLeft = 32;
            page.style.paddingRight = 32;
            page.style.paddingTop = 24;
            page.style.paddingBottom = 24;

            root.Add(page);

            var masthead =
                new Label("THE FRONTIER PRESS");

            masthead.style.fontSize = 32;
            masthead.style.unityFontStyleAndWeight =
                FontStyle.Bold;
            masthead.style.color =
                new Color(0.91f, 0.82f, 0.61f);

            page.Add(masthead);

            var location =
                new Label("RED CREEK STORY DESK");

            location.style.fontSize = 14;
            location.style.marginBottom = 24;
            location.style.color =
                new Color(0.70f, 0.62f, 0.48f);

            page.Add(location);

            var storyCard =
                new VisualElement();

            storyCard.style.paddingLeft = 20;
            storyCard.style.paddingRight = 20;
            storyCard.style.paddingTop = 18;
            storyCard.style.paddingBottom = 18;
            storyCard.style.marginBottom = 20;
            storyCard.style.backgroundColor =
                new Color(0.88f, 0.81f, 0.66f);

            page.Add(storyCard);

            var storyLabel =
                new Label("POSSIBLE CROWE SIGHTING");

            storyLabel.style.fontSize = 24;
            storyLabel.style.unityFontStyleAndWeight =
                FontStyle.Bold;
            storyLabel.style.color =
                new Color(0.17f, 0.12f, 0.07f);

            storyCard.Add(storyLabel);

            _status =
                new Label();

            _status.style.fontSize = 18;
            _status.style.unityFontStyleAndWeight =
                FontStyle.Bold;
            _status.style.marginTop = 10;
            _status.style.marginBottom = 10;

            storyCard.Add(_status);

            _summary =
                new Label();

            _summary.style.fontSize = 16;
            _summary.style.whiteSpace =
                WhiteSpace.Normal;
            _summary.style.color =
                new Color(0.20f, 0.15f, 0.09f);

            storyCard.Add(_summary);

            _factCount =
                new Label();

            _factCount.style.fontSize = 13;
            _factCount.style.marginTop = 12;
            _factCount.style.color =
                new Color(0.36f, 0.28f, 0.17f);

            storyCard.Add(_factCount);

            var sourcesTitle =
                new Label("SOURCES");

            sourcesTitle.style.fontSize = 18;
            sourcesTitle.style.unityFontStyleAndWeight =
                FontStyle.Bold;
            sourcesTitle.style.color =
                new Color(0.91f, 0.82f, 0.61f);
            sourcesTitle.style.marginBottom = 10;

            page.Add(sourcesTitle);

            _bartenderButton =
                CreateSourceButton(
                    "SILAS BELL  ·  SILVER SPUR");

            _bartenderButton.clicked +=
                OnBartenderClicked;

            page.Add(_bartenderButton);

            _stableButton =
                CreateSourceButton(
                    "CLARA DUNN  ·  RED CREEK LIVERY");

            _stableButton.clicked +=
                OnStableClicked;

            page.Add(_stableButton);

            _stationButton =
                CreateSourceButton(
                    "ELIAS WARD  ·  RED CREEK STATION  ·  INTERVIEW");

            _stationButton.clicked +=
                OnStationClicked;

            page.Add(_stationButton);

            _asymmetryProbeButton =
                CreateSourceButton(
                    "VERIFY ASYMMETRIC RUNTIME STATE");

            _asymmetryProbeButton.clicked +=
                OnAsymmetryProbeClicked;

            page.Add(
                _asymmetryProbeButton);

            _processingProbeButton =
                CreateSourceButton(
                    "VERIFY RESONANCE CHARACTER PROCESSING");

            _processingProbeButton.clicked +=
                OnProcessingProbeClicked;

            page.Add(
                _processingProbeButton);

            var hint =
                new Label(
                    "Every source contributes only what that source actually knows.");

            hint.style.fontSize = 12;
            hint.style.marginTop = 18;
            hint.style.color =
                new Color(0.62f, 0.55f, 0.43f);

            page.Add(hint);
        }

        private static Button CreateSourceButton(
            string text)
        {
            var button =
                new Button
                {
                    text = text
                };

            button.style.height = 52;
            button.style.marginBottom = 10;
            button.style.fontSize = 15;
            button.style.unityFontStyleAndWeight =
                FontStyle.Bold;

            return button;
        }

        private void OnBartenderClicked()
        {
            _story.InterviewBartender();
            Refresh();
        }

        private void OnStableClicked()
        {
            _story.InterviewStableKeeper();
            Refresh();
        }

        private void OnStationClicked()
        {
            _story.InterviewStationAgent();
            Refresh();
        }

        private void OnAsymmetryProbeClicked()
        {
            _story.RunAsymmetricStateProbe();
            Refresh();
        }

        private void OnProcessingProbeClicked()
        {
            _story.RunCharacterProcessingProbe();
            Refresh();
        }
        private void Refresh()
        {
            _status.text =
                _story.StoryStatus;

            _summary.text =
                _story.StorySummary;

            _factCount.text =
                _story.StoryConflicting
                    ? $"SOURCES: {_story.Reporter.Facts.Count}  ·  COMPETING NARRATIVES"
                    : $"SOURCES: {_story.Reporter.Facts.Count}";

            _bartenderButton.text =
                _story.BartenderInterviewed
                    ? "SILAS BELL  ·  INTERVIEWED"
                    : "SILAS BELL  ·  SILVER SPUR  ·  INTERVIEW";

            _bartenderButton.SetEnabled(
                !_story.BartenderInterviewed);

            _stableButton.text =
                _story.StableKeeperInterviewed
                    ? "CLARA DUNN  ·  INTERVIEWED"
                    : "CLARA DUNN  ·  RED CREEK LIVERY  ·  INTERVIEW";

            _stableButton.SetEnabled(
                !_story.StableKeeperInterviewed);

            _stationButton.text =
                _story.StationAgentInterviewed
                    ? "ELIAS WARD  ·  INTERVIEWED"
                    : "ELIAS WARD  ·  RED CREEK STATION  ·  INTERVIEW";

            _stationButton.SetEnabled(
                !_story.StationAgentInterviewed);

            _asymmetryProbeButton.text =
                _story.AsymmetricStateProbeComplete
                    ? $"ASYMMETRY VERIFIED  ·  TIMELINE {_story.ProcessingTimelineMoments}"
                    : "VERIFY ASYMMETRIC RUNTIME STATE";

            _asymmetryProbeButton.SetEnabled(
                _story.ProcessingReady &&
                !_story.AsymmetricStateProbeComplete);

            _processingProbeButton.text =
                _story.ProcessingProbeComplete
                    ? $"RESONANCE PROCESSING VERIFIED  ·  TIMELINE {_story.ProcessingTimelineMoments}"
                    : "VERIFY RESONANCE CHARACTER PROCESSING";

            _processingProbeButton.SetEnabled(
                _story.ProcessingReady &&
                !_story.ProcessingProbeComplete);

            _status.style.color =
                _story.StoryStatus switch
                {
                    "CONFLICTING" =>
                        new Color(0.62f, 0.12f, 0.10f),

                    "STRONG" =>
                        new Color(0.18f, 0.42f, 0.20f),

                    "DEVELOPING" =>
                        new Color(0.66f, 0.39f, 0.08f),

                    _ =>
                        new Color(0.48f, 0.32f, 0.18f)
                };
        }
    }
}


