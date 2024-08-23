using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SocialPlatforms.Impl;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class GameStart : MonoBehaviour
{
    //是否处于游戏模式
    bool IsGame;
    public bool IsCheck;
    public bool IsDanger;
    //长按时间，按多长时间算长按
    float tChang = 0, tChangAn;
    //生成障碍物间隔时间
    //float tGenerate;
    int Score;
    int MaxScore;
    //是否处于跳跃状态
    bool IsGrounded;
    public bool IsEnd;
    bool IsStart;
    public GameObject scoreText;
    GameObject Screen;
    int nowEnemy;
    public GameObject Player;
    GameObject[] Enemy;
    GameObject enemy;
    public GameObject Horizon;
    public GameObject Boss;
    GameObject Hand;
    GameObject canvas;
    GameObject start;
    GameObject end;
    //玩家竖直方向上的速度
    float vJump;
    //障碍物水平移动的速度
    float vEnemy;
    float vmin;
    float vmax;
    //玩家初始位置
    Vector2 startPosition;
    public GameObject StressBar1;
    public GameObject StressBar2;
    Image Bar1;
    Image Bar2;
    float tempStress_1;
    float tempStress_2;
    // Start is called before the first frame update
    void Awake()
    {
        //获取屏幕窗口大小（分辨率
        //Debug.Log("Width:"+UnityEngine.Screen.width+"Height:"+UnityEngine.Screen.height);
        IsGame = false;
        IsCheck = false;
        IsDanger = false;
        IsEnd = false;
        IsStart = false;
        tChang = 0; tChangAn = 0.3f;/*tGenerate = 0;*/
        if (Player != null)
        {
            Player.GetComponent<Player>().game = this;
            startPosition = Player.transform.position;

        }

        Screen = GameObject.Find("Screen");
        Screen.transform.GetChild(0).gameObject.SetActive(false);
        Screen.transform.GetChild(1).gameObject.SetActive(false);
        canvas = GameObject.Find("Front");
        start = canvas.transform.GetChild(3).gameObject;
        start.SetActive(true);
        end = canvas.transform.GetChild(4).gameObject;
        end.SetActive(false);
        nowEnemy = 0;
        Score = 0;
        if (PlayerPrefs.HasKey("MaxScore"))
        {
            MaxScore = PlayerPrefs.GetInt("MaxScore");
        }
        else
            MaxScore = 0;

        Hand = GameObject.Find("Hand");
        Boss = GameObject.Find("Boss");
        Boss.SetActive(false);
        if (Boss != null) Boss.GetComponent<Boss>().game = this;
        //导出版
        vJump = 4.75f;
        //vJump = 5f;
        //导出版
        //vmin = 4f;
        vmin = 5f;
        vEnemy = vmin;
        vmax = 9.5f;
        IsGrounded = true;
        Enemy = new GameObject[3];
        for (int i = 0; i < Enemy.Length; i++)
        {
            //载入敌人预制体
            Enemy[i] = Resources.Load("Prefabs/Enemy" + (i + 1)) as GameObject;
        }
        StressBar1.SetActive(false);
        StressBar2.SetActive(false);
        tempStress_1 = 0f;
        tempStress_2 = 0f;
        Bar1 = StressBar1.GetComponent<Image>();
        Bar2 = StressBar2.GetComponent<Image>();
        Bar1.fillAmount = 0.0f;
        Bar2.fillAmount = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        //GetKey包含GetKeyDown，但不包含GetKeyUp（与GetMouseButton同理）
        if (!IsEnd)
        {
            tempStress_1 = (float)(10f / 100f / (1f / Time.deltaTime));//临时压力值（增长量）
            tempStress_2 = (float)(5f / 100f / (1f / Time.deltaTime));//临时压力值（减少量）
            if (IsDanger)
            {
                Hand.GetComponent<Animator>().SetBool("Han", true);
            }
            else
                Hand.GetComponent<Animator>().SetBool("Han", false);

            if (Input.GetMouseButton(0))
            {
                Hand.GetComponent<Animator>().SetBool("Click", true);
                //AudioManager.Instance.PlaySfx_2("Click");
            }
            if (Input.GetMouseButtonUp(0))
            {
                Hand.GetComponent<Animator>().SetBool("Click", false);

            }

            if (IsGame)
            {
                if (IsCheck)
                {
                    IsCheck = false;
                    //提高下限
                    if (Bar2.fillAmount + (25f / 100f) >= 1)
                    {
                        IsEnd = true;
                    }
                    else
                    {
                        Bar2.fillAmount = Bar2.fillAmount + 25f / 100f;//黑色压力值
                        if (Bar1.fillAmount < Bar2.fillAmount)
                        {
                            Bar1.fillAmount = Bar2.fillAmount;
                        }
                    }

                }
                if (Screen != null)
                {
                    Screen.transform.GetChild(0).gameObject.SetActive(true);
                    Screen.transform.GetChild(1).gameObject.SetActive(false);

                }
                if ((Bar1.fillAmount - tempStress_2) > Bar2.fillAmount)//在下限以上，正常减少
                {
                    Bar1.fillAmount = Bar1.fillAmount - tempStress_2;
                }
                if ((Bar1.fillAmount - tempStress_2) <= Bar2.fillAmount)//在下限以下，减到下限
                {
                    Bar1.fillAmount = Bar2.fillAmount;
                }
                //分数
                Score++;
                //scoreText.GetComponent<TextMeshPro>().text = "分数：" + (Score/10).ToString();
                //导出版
                scoreText.GetComponent<TextMeshPro>().text = "分数：" + (Score / 3).ToString();

                //tGenerate += Time.deltaTime;
                //障碍物
                if (nowEnemy <= 0)
                {
                    nowEnemy++;
                    //每生成一个都会变得更快
                    if (vEnemy < vmax)
                        //导出版
                        vEnemy += Time.deltaTime * 8;
                    //vEnemy += Time.deltaTime * 40;
                    else
                        vEnemy = vmax;
                    var gameScreen = Screen.transform.GetChild(0);
                    enemy = Instantiate(Enemy[Random.Range(0, 3)], gameScreen);
                    enemy.transform.localScale /= 10;
                    //获取物体大小
                    var size = enemy.GetComponent<Renderer>().bounds.size;
                    var gamescreenSize = gameScreen.GetComponent<Renderer>().bounds.size;
                    enemy.transform.position = new Vector2(gameScreen.position.x + gamescreenSize.x / 2 + size.x / 2, Horizon.transform.position.y + size.y / 2);
                }
                if (enemy != null && !Player.GetComponent<Player>().IsCount)
                {
                    var gameScreen = Screen.transform.GetChild(0);
                    var gamescreenSize = gameScreen.GetComponent<Renderer>().bounds.size;
                    enemy.transform.position -= new Vector3(vEnemy * Time.deltaTime, 0, 0);
                    if (enemy.transform.position.x + enemy.GetComponent<Renderer>().bounds.size.x / 2 < gameScreen.position.x - gamescreenSize.x / 2)
                    {
                        Destroy(enemy);
                        nowEnemy--;
                    }
                }
                if (Input.GetMouseButton(0) && !Player.GetComponent<Player>().IsCount)
                {
                    tChang += Time.deltaTime;
                    if (tChang > tChangAn)
                    {
                        tChang = 0;
                        IsGame = false;
                    }
                }
                if (Input.GetMouseButtonUp(0) && !Player.GetComponent<Player>().IsCount)
                {
                    //检验是否着陆
                    //射线检测，距离略大于自身的y的一半
                    //注意是当这个物体不是任何物体的子物体时的localscale,同时需要通过限定层级来判断，自身处于另一层级才能避免检测到自身
                    var length = Player.GetComponent<Renderer>().bounds.size;
                    if (Physics2D.Raycast(Player.transform.position, Vector2.down, length.y / 2 + 0.1f, LayerMask.GetMask("Default")))
                    {
                        IsGrounded = true;
                    }
                    else
                        IsGrounded = false;

                    if (tChang <= tChangAn && IsGrounded)
                    {
                        tChang = 0;
                        //玩家跳跃
                        AudioManager.Instance.PlaySfx_2("Jump");
                        Player.GetComponent<Rigidbody2D>().velocity = new Vector2(0, vJump);
                    }
                }

            }
            //工作模式
            else if (IsStart)
            {
                if (Screen != null)
                {
                    Screen.transform.GetChild(1).gameObject.SetActive(true);
                    Screen.transform.GetChild(0).gameObject.SetActive(false);

                }
                if (Bar1.fillAmount + tempStress_1 < 1)
                {
                    Bar1.fillAmount = Bar1.fillAmount + tempStress_1;
                }
                if (Bar1.fillAmount + tempStress_1 >= 1)
                {
                    //游戏结束
                    IsEnd = true;
                }
                if (Input.GetMouseButtonUp(0) && !Player.GetComponent<Player>().IsCount)
                {
                    IsGame = true;
                }
            }
        }
        //游戏结束
        else
        {
            //失败显示
            AudioManager.Instance.musicSource.Stop();
            AudioManager.Instance.musicSource_1.Stop();
            AudioManager.Instance.sfxSource_1.Stop();
            StressBar1.SetActive(false);
            StressBar2.SetActive(false);
            Hand.GetComponent<Animator>().SetBool("Han", false);
            Screen.transform.GetChild(1).gameObject.SetActive(false);
            Screen.transform.GetChild(0).gameObject.SetActive(false);
            var gameAnim = Player.GetComponent<Animator>();
            gameAnim.SetBool("IsShock", false);
            if (Score > MaxScore)
            {
                MaxScore = Score;
            }
            PlayerPrefs.SetInt("MaxScore", MaxScore);
            var endCanvas = end.transform;
            end.SetActive(true);
            //导出版
            //endCanvas.GetChild(1).GetComponent<TextMeshProUGUI>().text = "分数：" + (Score / 10).ToString();
            //endCanvas.GetChild(2).GetComponent<TextMeshProUGUI>().text = "最高分：" + (MaxScore / 10).ToString();
            endCanvas.GetChild(1).GetComponent<TextMeshProUGUI>().text = "分数：" + (Score / 3).ToString();
            endCanvas.GetChild(2).GetComponent<TextMeshProUGUI>().text = "最高分：" + (MaxScore / 3).ToString();
            Boss.GetComponent<Animator>().SetBool("idle", true);
            Boss.SetActive(false);
            if (enemy != null)
            {
                Destroy(enemy);
                nowEnemy--;

            }
        }
    }
    public void EnterGame()
    {
        //var gameAnim= Screen.transform.GetChild(0).GetComponent<Animator>();
        AudioManager.Instance.musicSource.Play();
        AudioManager.Instance.musicSource_1.Play();
        AudioManager.Instance.musicSource_1.mute = true;
        var nowcolor = Player.GetComponent<SpriteRenderer>().color;
        var playerColor = nowcolor;
        playerColor.a = 1;
        Player.GetComponent<SpriteRenderer>().color = playerColor;
        IsEnd = false;
        IsCheck = false;
        Score = 0;
        StressBar1.SetActive(true);
        StressBar2.SetActive(true);
        Bar1.fillAmount = 0;
        Bar2.fillAmount = 0;
        Screen.transform.GetChild(0).gameObject.SetActive(true);
        start.gameObject.SetActive(false);
        end.gameObject.SetActive(false);
        Boss.transform.position = new Vector3(transform.position.x, -0.1f, 0);
        IsStart = true;
        IsGame = true;
        Boss.SetActive(true);
        Player.transform.position = startPosition;
        vEnemy = vmin;
    }
    public void PlayClick()
    {
        AudioManager.Instance.PlaySfx_2("Click");
    }
}
