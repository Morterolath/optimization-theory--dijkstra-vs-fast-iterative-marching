using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public FMMTester Tester;
    public Button B_Dijkstra;
    public Button B_FastMarching;
    public Button B_Costs;
    public Button B_Walkability;
    public Button B_Distance;
    public Button B_Flow;
    public Button B_Path;

    private void Awake()
    {
        B_Dijkstra.onClick.AddListener(() => Tester.Algorithm = DistanceAlgo.Dijkstra);
        B_FastMarching.onClick.AddListener(() => Tester.Algorithm = DistanceAlgo.FastMarching);

        B_Costs.onClick.AddListener(() => Tester._debugCost = !Tester._debugCost);
        B_Walkability.onClick.AddListener(() => Tester._debugWalkability = !Tester._debugWalkability);
        B_Distance.onClick.AddListener(() => Tester._debugGeodesicDistance = !Tester._debugGeodesicDistance);
        B_Flow.onClick.AddListener(() => Tester._debugFlow = !Tester._debugFlow);
        B_Path.onClick.AddListener(() => Tester._debugPath = !Tester._debugPath);
    }
}