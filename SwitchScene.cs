using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SwitchScene : MonoBehaviour
{


public void switchScenes (string DressUp)
{
SceneManager.LoadScene(DressUp);
}


}