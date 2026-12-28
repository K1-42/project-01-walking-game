using UnityEngine;
using TMPro;
using UnityEngine.UI;


[System.Serializable]
public class RoadPoint
{
    public string name;
    public float distanceKm;

    [TextArea]
    public string logText;
}

public class WalkingGameController : MonoBehaviour
{
    [SerializeField]
    private Slider progressSlider;

    [SerializeField]
    private TMP_Text stepText;

    [SerializeField]
    private long steps = 0;

    [SerializeField]
    private float roadDistanceKm = 10.0f;

    [SerializeField]
    private RoadPoint[] roadPoints;

    [SerializeField]
    private TMP_Text journeyLogText;

    /**
     * Start is called once before the first execution of Update after the MonoBehaviour is created
     */
    void Start()
    {
        RefreshDisplay();
    }

    /**
     * 外部から歩数を設定する
     */
    public void SetSteps(long steps)
    {
        this.steps = System.Math.Max(steps, 0L);

        RefreshDisplay();
    }

    /**
     * 現在の歩数をもとにゲーム画面を更新する
     */
    private void RefreshDisplay()
    {
        float distanceKm = CalculateDistanceKm();

        float traveledKm = Mathf.Min(distanceKm, roadDistanceKm);

        float remainingKm = Mathf.Max(roadDistanceKm - traveledKm, 0);

        UpdateProgressBar(traveledKm);
        UpdateDisplay(distanceKm, traveledKm, remainingKm);
    }

    /**
     * ゲーム部分：歩数から距離の計算
     */
    private float CalculateDistanceKm()
    {
        return steps * 0.0007f;
    }

    /**
     * ゲーム部分：スライドバーの表示更新
     */
    private void UpdateProgressBar(float traveledKm)
    {
        progressSlider.minValue = 0;
        progressSlider.maxValue = roadDistanceKm;
        progressSlider.value = traveledKm;
    }

    /**
     * ゲーム部分：距離の数字更新
     */
    private void UpdateDisplay(
    float distanceKm,
    float traveledKm,
    float remainingKm)
    {
        string pointText = "";

        RoadPoint currentPoint = null;
        RoadPoint nextPoint = null;

        foreach (RoadPoint point in roadPoints)
        {
            if (traveledKm >= point.distanceKm - 0.001f)
            {
                currentPoint = point;
            }
            else
            {
                nextPoint = point;
                break;
            }
        }

        if (currentPoint != null)
        {
            pointText += $"到着 : {currentPoint.name}\n";
            journeyLogText.text = currentPoint.logText;
        } else
        {
            journeyLogText.text = "";
        }

        if (nextPoint != null)
        {
            float distanceToPointKm =
                Mathf.Max(nextPoint.distanceKm - traveledKm, 0);

            pointText +=
                $"次の目的地 : {nextPoint.name}\n" +
                $"次までの距離 : {distanceToPointKm:F2} km\n";
        }
        else
        {
            pointText += "目的地に到着！\n";
        }

        stepText.text =
            $"歩数 : {steps}\n" +
            $"距離 : {distanceKm:F2} km\n" +
            $"進捗 : {traveledKm:F2} / {roadDistanceKm:F2} km\n" +
            pointText +
            $"残り : {remainingKm:F2} km";
    }
}
