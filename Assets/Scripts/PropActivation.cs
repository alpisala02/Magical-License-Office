using UnityEngine;

public class PropActivation : MonoBehaviour
{
    [SerializeField] private AudioClipName activationClipName;
    [SerializeField] private AudioClipName deactivationClipName;
    [SerializeField] private GameObject propObj;
    void Start()
    {
        
    }

    public void ActivateProp()
    {
        SoundManager.Instance.PlaySfx(propObj.activeInHierarchy ? deactivationClipName : activationClipName);
        propObj.SetActive(!propObj.activeInHierarchy);
    }
}
