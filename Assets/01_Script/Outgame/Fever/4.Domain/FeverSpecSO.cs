using UnityEngine;

// FeverSpec 하나를 들고 있는 ScriptableObject. Create 메뉴에서 에셋을 만든다.
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec = new FeverSpec();

    // 피버 기획 값
    public FeverSpec Spec => _spec;
}
