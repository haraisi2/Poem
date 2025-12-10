using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    [Header("Windows")]
    public GameObject window1;
    public GameObject window2;
    public GameObject window3;

    [Header("Buttons")]
    public List<GameObject> poetInfoButtonList = new List<GameObject>();
    public List<GameObject> poetNameButtonList = new List<GameObject>();
    int currentIndex = -1;

    [Header("Poem Text")]
    public TMP_Text poemTitleText;
    public TMP_Text poetNameText;
    public TMP_Text poemText;

    [Header("Audio")]
    public AudioSource audioSource;
    public List<AudioClip> audioClipList;

    [Header("Poem Class")]
    public List<Poem> poemList = new List<Poem>();

    [Header("Waiting Time")]
    public float watingTime = 60f;

    bool isWaiting = false;

    public class Poem //시 제목, 시인 이름, 시 내용 포함하는 클래스
    {
        string poemTitle; //시 제목
        string poetName; //시인의 이름
        List<string> poemParagraphList = new List<string>(); //시 내용, 한 번에 출력할 단위로 분할해서 추가
        List<float> passTimeList = new List<float>(); //페이지 넘어가는 시간 입력
        float speed;

        public Poem(string poemTitle, string poetName, List<string> poemParagraphList, List<float> passTimeList, float speed)
        {
            this.poemTitle = poemTitle;
            this.poetName = poetName;
            this.poemParagraphList = poemParagraphList;
            this.passTimeList = passTimeList;
            this.speed = speed;
        }

        public string GetPoemTitle()
        {
            return poemTitle;
        }

        public string GetPoetName()
        {
            return poetName;
        }

        public string GetPoemParagraph(int index)
        {
            if (index < poemParagraphList.Count)
            {
                return poemParagraphList[index];
            }
            else
            {
                return "";
            }
        }

        public int GetCount()
        {
            return poemParagraphList.Count;
        }

        public float GetPassTime(int index)
        {
            if (index < passTimeList.Count)
            {
                return passTimeList[index];
            }
            else
            {
                return 0f;
            }
        }

        public float GetSpeed()
        {
            return speed;
        }
    }

    #region Button

    public void Button_Start() //window1에서 window2로 넘어가는 버튼
    {
        window1.SetActive(false);
        window2.SetActive(true);
        window3.SetActive(false);
    }

    public void Button_SelectPoet()
    {
        GameObject clicked = EventSystem.current.currentSelectedGameObject;
        //Debug.Log(clicked.name);

        if (poetInfoButtonList.Count == 7)
        {
            if (clicked.name.Equals(poetInfoButtonList[0].name) || clicked.name.Equals(poetNameButtonList[0].name))
            {
                currentIndex = 0;
            }
            else if (clicked.name.Equals(poetInfoButtonList[1].name) || clicked.name.Equals(poetNameButtonList[1].name))
            {
                currentIndex = 1;
            }
            else if (clicked.name.Equals(poetInfoButtonList[2].name) || clicked.name.Equals(poetNameButtonList[2].name))
            {
                currentIndex = 2;
            }
            else if (clicked.name.Equals(poetInfoButtonList[3].name) || clicked.name.Equals(poetNameButtonList[3].name))
            {
                currentIndex = 3;
            }
            else if (clicked.name.Equals(poetInfoButtonList[4].name) || clicked.name.Equals(poetNameButtonList[4].name))
            {
                currentIndex = 4;
            }
            else if (clicked.name.Equals(poetInfoButtonList[5].name) || clicked.name.Equals(poetNameButtonList[5].name))
            {
                currentIndex = 5;
            }
            else if (clicked.name.Equals(poetInfoButtonList[6].name) || clicked.name.Equals(poetNameButtonList[6].name))
            {
                currentIndex = 6;
            }

            //Debug.Log(currentIndex);
        }

        if (currentIndex >= 0 && audioClipList.Count > currentIndex && poemList.Count > currentIndex)
        {
            window1.SetActive(false);
            window2.SetActive(false);
            window3.SetActive(true);

            StopAllCoroutines();
            StartCoroutine(RunPoem());
        }

    }

    #endregion

    #region Poem

    public void InitPoem() //시 관련 내용 초기화
    {
        string poemTitle = "별 헤는 밤";
        string poetName = "윤동주";
        List<string> poemParagraphList = new List<string>() { "계절이 지나가는 하늘에는\n가을로 가득 차 있습니다.\n\n나는 아무 걱정도 없이\n가을 속의 별들을 다 헤일 듯합니다.",
            "가슴속에 하나둘 새겨지는 별을\n이제 다 못헤는 것은\n쉬이 아침이 오는 까닭이요,\n내일 밤이 남은 까닭이요,\n아직 나의 청춘이 다하지 않은 까닭입니다.",
            "별 하나에 추억과\n별 하나에 사랑과\n별 하나에 쓸쓸함과\n별 하나에 동경과\n별 하나에 시와\n별 하나에 어머니, 어머니,",
            "어머님, 나는 별 하나에 아름다운 말 한마디씩 불러 봅니다. 소학교 때 책상을 같이했던 아이들의 이름과, 패, 경, 옥 이런 이국 소녀들의 이름과, 벌써 아기 어머니가 된 계집애들의 이름과, 가난한 이웃 사람들의 이름과, 비둘기, 강아지, 토끼, 노새, 노루, '프랑시스 잠', '라이너 마리아 릴케' 이런 시인의 이름을 불러봅니다.",
            "이네들은 너무나 멀리 있습니다.\n별이 아스라이 멀듯이.\n\n어머님,\n그리고 당신은 멀리 북간도에 계십니다.",
            "나는 무엇인지 그리워\n이 많은 별빛이 내린 언덕 위에\n내 이름자를 써 보고\n흙으로 덮어 버리었습니다.\n\n딴은 밤을 새워 우는 벌레는\n부끄러운 이름을 슬퍼하는 까닭입니다.",
            "그러나 겨울이 지나고 나의 별에도 봄이 오면\n무덤 위에 파란 잔디가 피어나듯이\n내 이름자 묻힌 언덕 위에도\n자랑처럼 풀이 무성할 거외다.\n\n <1941. 11. 5.>"};
        List<float> passTimeList = new List<float>() { 12f, 13f, 16f, 34f, 13f, 17f, 19f };
        Poem poem1 = new Poem(poemTitle, poetName, poemParagraphList, passTimeList, 0.17f);
        poemList.Add(poem1);

        poemTitle = "어서 너는 오너라";
        poetName = "박두진";
        poemParagraphList = new List<string>() {"복사꽃이 피었다고 일러라. 살구꽃도 피었다고 일러라. 너희 오오래 정들이고 살다 간 집, 함부로 함부로 짓밟힌 울타리에, 앵두꽃도 오얏꽃도 피었다고 일러라. 낮이면 벌떼와 나비가 날고, 밤이면 소쩍새가 울더라고 일러라.",
            "다섯 뭍과 여섯 바다와, 철이야. 아득한 구름 밖, 아득한 하늘가에, 나는 어디로 향을 해야 너와 마주 서는 게냐.",
            "달 밝으면 으레 뜰에 앉아 부는 내 피리의 서른 가락도 너는 못 듣고, 골을 헤치며 산에 올라 아침마다, 푸른 봉우리에 올라서면, 어어이 어어이 소리 높여 부르는 나의 음성도 너는 못듣는다.",
            "어서 너는 오너라. 별들 서로 구슬피 헤어지고, 별들 서로 정답게 모이는 날, 흩어졌던 너이 형 아우 총총히 돌아오고, 흩어졌던 네 순이도 누이도 돌아오고, 너와 나와 자라난, 막쇠도 돌이도 복술이도 왔다.",
            "눈물과 피와 푸른 빛 깃발을 날리며 오너라. 비둘기와 꽃다발과 푸른 빛 깃발을 날리며 너는 오너라.",
            "복사꽃 피고, 살구꽃 피는 곳, 너와 나와 뒤놀며 자라난, 푸른 보리밭에 남풍은 불고, 젖빛 구름, 보오얀 구름 속에 종달새는 운다. 기름진 냉이꽃 향기로운 언덕, 여기 푸른 잔디밭에 누워서, 철이야, 너는 늴늴늴 가락 맞춰 풀피리나 불고, 나는, 나는, 두둥실 두둥실 붕새춤 추며, 막쇠와, 돌이와, 복술이랑 함께, 우리, 우리, 옛날을, 옛날을, 뒹굴어보자."
        };
        passTimeList = new List<float>() { 23.5f, 13f, 20.5f, 27f, 11.5f, 42f };
        Poem poem2 = new Poem(poemTitle, poetName, poemParagraphList, passTimeList, 0.18f);
        poemList.Add(poem2);

        poemTitle = "향수";
        poetName = "정지용";
        poemParagraphList = new List<string>() { "",
            "넓은 벌 동쪽 끝으로\r\n옛이야기 지줄대는 실개천이 회돌아 나가고,\r\n얼룩백이 황소가\r\n해설피 금빛 게으른 울음을 우는 곳,\r\n그 곳이 참하 꿈엔들 잊힐리야.",
            "질화로에 재가 식어지면\r\n뷔인 밭에 밤바람 소리 말을 달리고,\r\n엷은 조름에 겨운 늙으신 아버지가\r\n짚벼개를 돋아 고이시는 곳,\r\n그 곳이 참하 꿈엔들 잊힐리야.",
            "흙에서 자란 내 마음\r\n파아란 하늘 빛이 그립어\r\n함부로 쏜 활살을 찾으려\r\n풀섶 이슬에 함추름 휘적시든 곳,\r\n그 곳이 참하 꿈엔들 잊힐리야.",
            "전설 바다에 춤추는 밤물결 같은\r\n검은 귀밑머리 날리는 어린 누의와\r\n아무러치도 않고 여쁠것도 없는\r\n사철 발벗은 안해가\r\n따가운 해ㅅ살을 등에지고 이삭 줏던 곳,\r\n그 곳이 참하 꿈엔들 잊힐리야.",
            "하늘에는 석근 별\r\n알수도 없는 모래성으로 발을 옮기고,\r\n서리 까마귀 우지짖고 지나가는 초라한 집웅,\r\n흐릿한 불빛에 돌아 앉어 도란 도란거리는 곳,\r\n그 곳이 참하 꿈엔들 잊힐리야."};
        passTimeList = new List<float>() { 2f, 17f, 14.5f, 14.5f, 18.5f, 17f };
        Poem poem3 = new Poem(poemTitle, poetName, poemParagraphList, passTimeList, 0.16f);
        poemList.Add(poem3);

        poemTitle = "8월 보름달";
        poetName = "이흡";
        poemParagraphList = new List<string>() { "팔월도 보름날 명낭한 한낮\r\n엄청난 새 역사의 수레는 굴렀나니",
            "그립고 보곱핫어라 찬란한 오늘\r\n고흔 선물 실고 임은 도라오셔라",
            "임이 오심에 헛된길 아님을 알고\r\n임이 오시기 애 쓰심을 아오나니",
            "시샘이 있아오리 타남이 있아오리 길은 한길이오니\r\n겨레여! 곱게 뫼실진저 조악돌을 쓸지어다",
            "오롯 모두를 바치오리 애낌이 있아오리\r\n어찌 한 자 한 획을 소흘하게 하오리까",
            "임이 오시매 헛된길 아님을 알고\r\n임이 오시기 애 쓰심을 아오나니"};
        passTimeList = new List<float>() { 7f, 8f, 7.5f, 11.5f, 8.5f, 7.5f };
        Poem poem4 = new Poem(poemTitle, poetName, poemParagraphList, passTimeList, 0.17f);
        poemList.Add(poem4);

        poemTitle = "그날이 오면";
        poetName = "심훈";
        poemParagraphList = new List<string>() { "그날이 오면 그날이 오면은\r\n삼각산이 이러나 더덩실 춤이라도 추고\r\n한강물이 뒤집혀 룡소슴칠 그날이,\r\n이 목숨이 끊지기 전에 와 주기만 하량이면,\r\n나는 밤한을에 날르는 까마귀와 같이\r\n종로의 인경을 머리로 드리바더 울리오리다,\r\n두개골은 깨어저 산산조각이 나도깃버서\r\n죽사오매 오히려 무슨 한이 남으오리까.",
            "그날이 와서 오오 그날이 와서\r\n육조 앞 넓은 길을 울며 뛰며 딩구러도\r\n그래도 넘치는 깃븜에 가슴이 미어질 듯 하거든\r\n드는 칼로 이 몸의 가죽이라도 벗겨서\r\n커다란 북을 만들어 둘처메고는\r\n여러분의 행렬에 앞장을 서오리다\r\n우렁찬 그 소리를 한 번이라도 듯기만 하면\r\n그 자리에 꺽구러져도 눈을 감겠소이다"};
        passTimeList = new List<float>() { 33f, 35f };
        Poem poem5 = new Poem(poemTitle, poetName, poemParagraphList, passTimeList, 0.18f);
        poemList.Add(poem5);

        poemTitle = "승무";
        poetName = "조지훈";
        poemParagraphList = new List<string>() { "얇은 사 하이얀 고깔은\r\n고이 접어서 나빌레라.",
            "파르라니 깎은 머리\r\n박사 고깔에 감추오고,\r\n\n두 볼에 흐르는 빛이\r\n정작으로 고와서 서러워라.",
            "빈 대에 황촉불이 말없이 녹는 밤에\r\n오동잎 잎새마다 달이 지는데,\r\n\n소매는 길어서 하늘은 넓고,\r\n돌아설 듯 날아가며 사뿐히 접어 올린 외씨버선이여.",
            "까만 눈동자 살포시 들어\r\n먼 하늘 한 개 별빛에 모두오고,\r\n\n복사꽃 고운 뺨에 아롱질 듯 두 방울이야\r\n세사에 시달려도 번뇌는 별빛이라.",
            "휘어져 감기우고 다시 접어 뻗는 손이\r\n깊은 마음 속 거룩한 합장인 양하고,\r\n이 밤사 귀또리도 지새우는 삼경인데,\r\n얇은 사 하이얀 고깔은 고이 접어서 나빌레라."};
        passTimeList = new List<float>() { 5f, 10.5f, 17.5f, 33f, 20f };
        Poem poem6 = new Poem(poemTitle, poetName, poemParagraphList, passTimeList, 0.17f);
        poemList.Add(poem6);

        poemTitle = "광야";
        poetName = "이육사";
        poemParagraphList = new List<string>() {"까마득한 날에\r\n하늘이 처음 열리고\r\n어데 닭 우는 소리 들렸으랴",
            "모든 산맥들이\r\n바다를 연모해 휘달릴 때도\r\n참아 이곳을 범하던 못하였으리라",
            "끊임없는 광음을\r\n부즈런한 계절이 피어선 지고\r\n큰 강물이 비로소 길을 열었다",
            "지금 눈 나리고\r\n매화 향기 홀로 아득하니\r\n내 여기 가난한 노래의 씨를 뿌려라",
            "다시, 천고의 뒤에\r\n백마 타고 오는 초인이 있어\r\n이 광야에서 목놓아 부르게 하리라"};
        passTimeList = new List<float>() { 6.5f, 7.2f, 8.3f, 7.5f, 8f };
        Poem poem7 = new Poem(poemTitle, poetName, poemParagraphList, passTimeList, 0.17f);
        poemList.Add(poem7);
    }

    public void ClearPage()
    {
        poemTitleText.text = "";
        poetNameText.text = "";
        poemText.text = "";
    }

    public IEnumerator RunPoem() //시를 출력하고 읽기 시작
    {
        audioSource.Stop();
        ClearPage();

        int index = 0;
        int count = poemList[currentIndex].GetCount();
        StringBuilder poemStringBulider = new StringBuilder();
        string paragraph;
        float passTime = poemList[currentIndex].GetPassTime(0);
        float speed = poemList[currentIndex].GetSpeed();

        poemTitleText.text = poemList[currentIndex].GetPoemTitle();
        poetNameText.text = poemList[currentIndex].GetPoetName();

        Color baseColor = poemText.color;

        yield return new WaitForSeconds(2f);


        audioSource.clip = audioClipList[currentIndex];
        audioSource.Play();

        while (true)
        {
            poemStringBulider.Clear();
            paragraph = poemList[currentIndex].GetPoemParagraph(index);
            passTime = poemList[currentIndex].GetPassTime(index);

            StartCoroutine(SetPassTime(passTime));
            for (int i = 0; i < paragraph.Length; i++)
            {
                // 마지막 글자 반영 직전까지의 문자열
                string before = poemStringBulider.ToString();

                // 출력할 글자
                char c = paragraph[i];

                string hexR = Mathf.RoundToInt(baseColor.r * 255).ToString("X2");
                string hexG = Mathf.RoundToInt(baseColor.g * 255).ToString("X2");
                string hexB = Mathf.RoundToInt(baseColor.b * 255).ToString("X2");

                // 출력 문자열에 마지막 글자를 투명하게 넣기
                poemText.text = before + $"<color=#{hexR}{hexG}{hexB}00>{c}</color>";

                // 마지막 글자 페이드인
                StartCoroutine(FadeLastChar(before, c, speed));
                poemStringBulider.Append(c);

                //poemStringBulider.Append(paragraph[i]);
                //poemText.text = poemStringBulider.ToString();
                yield return new WaitForSeconds(speed);
            }

            while (isWaiting)
            {
                yield return new WaitForSeconds(0.1f);
            }

            index++;
            //Debug.Log("현재 문단: " + index);

            if (index == count)
            {
                break;
            }
        }

        StartCoroutine(WaitControl());
    }

    public IEnumerator SetPassTime(float time)
    {
        isWaiting = true;

        yield return new WaitForSecondsRealtime(time);

        isWaiting = false;
    }

    public IEnumerator FadeLastChar(string before, char lastChar, float duration)
    {
        float alpha = 0f;

        Color baseColor = poemText.color;

        while (alpha < duration)
        {
            alpha += Time.deltaTime / duration;
            int a = Mathf.RoundToInt(alpha * 255);
            string hexA = a.ToString("X2");

            string hexR = Mathf.RoundToInt(baseColor.r * 255).ToString("X2");
            string hexG = Mathf.RoundToInt(baseColor.g * 255).ToString("X2");
            string hexB = Mathf.RoundToInt(baseColor.b * 255).ToString("X2");

            poemText.text = before + $"<color=#{hexR}{hexG}{hexB}{hexA}>{lastChar}</color>";

            yield return null;
        }

        // 마지막에 완전한 글자로 확정
        poemText.text = before + lastChar;
    }

    public IEnumerator WaitControl()
    {
        Debug.Log("대기 시작");

        yield return new WaitForSeconds(watingTime);

        Debug.Log("대기 종료");

        window1.SetActive(true);
        window2.SetActive(false);
        window3.SetActive(false);

        ClearPage();
    }

    #endregion

    #region Monobehaviour

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        window1.SetActive(true);
        window2.SetActive(false);
        window3.SetActive(false);

        InitPoem();
    }

    // Update is called once per frame
    void Update()
    {

    }

    #endregion
}
