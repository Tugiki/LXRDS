using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System.Collections;
using UnityEngine.Networking;

public partial class Game : MonoBehaviour
{
    public Hero[] heroes;
    public Gear[] items;
    public Transform ui;
    public Camera view;
    public AudioSource audioSource;
    public AudioClip clashSound, attackSound, buttonSound;
    public string server="http://127.0.0.1:5080";
    public Catalog Data() => new Catalog { heroes=heroes.Select(h=>h.stats).ToArray(), items=items.Select(i=>i.stats).ToArray() };
}
