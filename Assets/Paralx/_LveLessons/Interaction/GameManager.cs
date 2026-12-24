using UnityEngine;
using UnityEngine.SceneManagement;

namespace _LveLessons.Interaction
{
    public class GameManager : MonoBehaviour
    {


        public void ResetGameProgress()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
        }
    }
}