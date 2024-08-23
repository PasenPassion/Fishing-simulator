using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;

public class Boss : MonoBehaviour
{
    public GameStart game;
    bool IsChecked;
    bool IsTantou;
    GameObject screen;
    float tYu;
    //当前速度，行走速度
    float v, Vwalk;

    float t, tStart;
    ////提前几秒预兆,探头持续时长，距离上次探头间隔
    //float tYu,tTan,tInterval;
    ////探了几次头
    //int tanTimes;
    struct tantou
    {
        //单次探头时长，每次探头间隔
        public float tTan, tInterval;
        //探头总次数
        public int TanTimes;
    }
    List<tantou> Tantou;
    // Start is called before the first frame update
    private void Awake()
    {
        IsChecked = false;
        IsTantou = false;
        Vwalk = 1.5f;
        v = Vwalk;
        tYu = 0.8f;
        t = 0; tStart = Random.Range(0f, 0.5f);
        //tYu = 0.8f;
        //tTan = 0;tInterval = 0;tanTimes = 0;

        Tantou = new List<tantou>();
        tantou tantou_1 = new tantou();
        tantou_1.tTan = 0.5f; tantou_1.tInterval = 1f; tantou_1.TanTimes = 2;
        Tantou.Add(tantou_1);
        tantou_1.tTan = 1f; tantou_1.tInterval = 1.5f; tantou_1.TanTimes = 2;
        Tantou.Add(tantou_1);
        tantou_1.tTan = 2f; tantou_1.tInterval = 0f; tantou_1.TanTimes = 1;
        Tantou.Add(tantou_1);
        tantou_1.tTan = 0f; tantou_1.tInterval = 0f; tantou_1.TanTimes = 0;
        Tantou.Add(tantou_1);
        //游戏屏幕
        screen = GameObject.Find("Screen").transform.GetChild(0).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsTantou)
        {
            //只播放一次
            AudioManager.Instance.musicSource.mute = false;
            transform.position = new Vector3(transform.position.x, -0.1f, 0);
            transform.position += new Vector3(v * Time.deltaTime, 0, 0);

            if (transform.position.x < -8)
            {
                //向右
                v = Vwalk;
            }
            if (transform.position.x > 8)
            {
                //向左
                v = -Vwalk;

            }
            AnimatorStateInfo info = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
            if (info.IsName("idle"))
            {
                if (v > 0)
                {
                    GetComponent<SpriteRenderer>().flipX = false;

                }
                else
                    GetComponent<SpriteRenderer>().flipX = true;

            }
        }

        var screenSize = screen.GetComponent<Renderer>().bounds.size;

        if ((transform.position.x > -8 && transform.position.x < (-screenSize.x / 2 - 1)) || (transform.position.x > (screenSize.x / 2 + 1) && transform.position.x < 8))
        {
            if (!AudioManager.Instance.sfxSource_1.isPlaying)
                AudioManager.Instance.musicSource_1.mute = false;
            else
                AudioManager.Instance.musicSource_1.mute = true;
        }
        else
        {
            AudioManager.Instance.musicSource_1.mute = true;
        }

        //处于可侦查范围
        if ((transform.position.x > -7.5 && transform.position.x < (-screenSize.x / 2 - 1)) || (transform.position.x > (screenSize.x / 2 + 1) && transform.position.x < 7.5))
        {

            game.IsDanger = true;
            GetComponent<Animator>().SetBool("idle", false);
            //未执行过探头函数
            if (!IsChecked)
            {
                t += Time.deltaTime;
                if (t > tStart)
                {
                    IsChecked = true;
                    t = 0;
                    tStart = Random.Range(0f, 0.5f);


                    int i = Random.Range(0, Tantou.Count);
                    var sequence = DOTween.Sequence();
                    //老板探头动画
                    for (int j = 0; j < Tantou[i].TanTimes; j++)
                    {
                        sequence.InsertCallback((tYu + Tantou[i].tTan + Tantou[i].tInterval) * j, () =>
                        {
                            if ((transform.position.x > -7.5 && transform.position.x < (-screenSize.x / 2 - 1)) ||
                                    (transform.position.x > (screenSize.x / 2 + 1) && transform.position.x < 7.5))
                            {
                                //Debug.Log(1);
                                //停止行走音乐
                                AudioManager.Instance.musicSource.mute = true;
                                IsTantou = true;
                                GetComponent<Animator>().SetBool("Yu", true);

                            }
                            else
                                sequence.Kill();
                        });
                        sequence.InsertCallback(tYu * (j + 1) + (Tantou[i].tTan + Tantou[i].tInterval) * j, () =>
                        {
                            //pos = transform.position;
                            GetComponent<Animator>().SetBool("Yu", false);
                            if ((transform.position.x > -7.5 && transform.position.x < (-screenSize.x / 2 - 1)) && IsTantou)
                            {
                                AudioManager.Instance.PlaySfx_1("Tantou" + Random.Range(1, 3));
                                AudioManager.Instance.musicSource_1.mute = true;
                                GetComponent<SpriteRenderer>().flipX = false;
                                transform.position = new Vector3(-5.96f, 0.96f, 0);
                                //GetComponent<SpriteRenderer>().sortingOrder = 2;
                                transform.GetChild(0).localPosition = new Vector3(1.17f, -4.29f, 0);
                                GetComponent<Animator>().SetBool("Left", true);
                                game.IsCheck = true;
                            }
                            else if ((transform.position.x > (screenSize.x / 2 + 1) && transform.position.x < 7.5) && IsTantou)
                            {
                                AudioManager.Instance.PlaySfx_1("Tantou" + Random.Range(1, 3));
                                AudioManager.Instance.musicSource_1.mute = true;
                                GetComponent<SpriteRenderer>().flipX = false;
                                transform.position = new Vector3(5.83f, 0.82f, 0);
                                //GetComponent<SpriteRenderer>().sortingOrder = 2;
                                transform.GetChild(0).localPosition = new Vector3(-1.07f, -4.19f, 0);
                                GetComponent<Animator>().SetBool("Right", true);
                                game.IsCheck = true;
                            }
                        });
                        //sequence.InsertCallback(tYu * (j + 1) + (Tantou[i].tTan + Tantou[i].tInterval) * j+0.4f, () =>
                        //{
                        //    if ((transform.position.x > -7.5 && transform.position.x < (-screenSize.x / 2 - 1)) ||
                        //        (transform.position.x > (screenSize.x / 2 + 1) && transform.position.x < 7.5))
                        //    {
                        //        game.IsCheck = true;
                        //    }
                        //});
                        //每次探头结束
                        sequence.InsertCallback((Tantou[i].tTan + tYu) * (j + 1) + Tantou[i].tInterval * j, () =>
                        {
                            IsTantou = false;
                            //transform.position = pos;
                            game.IsCheck = false;
                            //GetComponent<SpriteRenderer>().sortingOrder = -2;
                            transform.GetChild(0).gameObject.SetActive(false);
                            GetComponent<Animator>().SetBool("idle", true);
                            if (GetComponent<Animator>().GetBool("Left"))
                            {
                                GetComponent<Animator>().SetBool("Left", false);

                            }
                            else if (GetComponent<Animator>().GetBool("Right"))
                            {
                                GetComponent<Animator>().SetBool("Right", false);

                            }
                        });

                    }
                }
            }


        }
        else
        {
            AudioManager.Instance.sfxSource_1.Stop();
            GetComponent<Animator>().SetBool("idle", true);
            GetComponent<Animator>().SetBool("Yu", false);
            IsChecked = false;
            game.IsDanger = false;
        }

    }
}
