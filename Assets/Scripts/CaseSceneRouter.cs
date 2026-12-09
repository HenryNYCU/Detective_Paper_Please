using UnityEngine;
using UnityEngine.SceneManagement;

// 先提供場景入口，等真正建立場景並加入 Build Profiles 後才會載入。
// 不會因尚未建立場景就發生例外，亦不會錯誤扣除夜晚行動。
public class CaseSceneRouter : MonoBehaviour
{
    public string officeScene = "DialoguePrototype共編";
    public string streetScene = "TownStreet_Night";
    public string clinicAlleyScene = "ClinicAlley_Night";
    public string eastRoadScene = "EastRoad_Night";
    public string barnScene = "XieBarn_Night";

    public bool TryGoToLocation(string locationID, int day)
    {
        string scene = "";
        if (locationID == "street") scene = streetScene;
        else if (locationID == "clinic" && day >= 2) scene = clinicAlleyScene;
        else if (locationID == "east" && day >= 3) scene = eastRoadScene;
        else if (locationID == "barn" && day >= 5) scene = barnScene;

        if (string.IsNullOrEmpty(scene))
        {
            CaseFeedbackToast.TryShow("這個地點今天尚未開放；先從人物訪談尋找線索。");
            return false;
        }
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            CaseFeedbackToast.TryShow("場景「" + scene + "」尚未建立或加入場景清單。今晚不扣除行動次數。");
            Debug.LogWarning("待建立夜間場景：" + scene);
            return false;
        }
        SceneManager.LoadScene(scene);
        return true;
    }
}
