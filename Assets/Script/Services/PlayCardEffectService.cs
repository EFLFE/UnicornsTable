using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class PlayCardEffectService : UdonSharpBehaviour
{
    const int TOTAL_PS = 6;
    const float END_PS_TIME = 7.5f;

    [SerializeField] ParticleSystem babyAndCommonUnicornPS;
    [SerializeField] ParticleSystem magicUnicornPS;
    [SerializeField] ParticleSystem bonusUnicornPS;
    [SerializeField] ParticleSystem debuffUnicornPS;
    [SerializeField] ParticleSystem spellUnicornPS;
    [SerializeField] ParticleSystem tpruUnicornPS;

    GameController game;
    float babyAndCommonUnicornRateOverTime;
    float magicUnicornRateOverTime;
    float bonusUnicornRateOverTime;
    float debuffUnicornRateOverTime;
    float spellUnicornRateOverTime;
    float tpruUnicornRateOverTime;

    ParticleSystem[] livePS;
    float[] livePSTime;

    public void Init(GameController game)
    {
        this.game = game;
        babyAndCommonUnicornRateOverTime = babyAndCommonUnicornPS.emission.rateOverTime.constant;
        magicUnicornRateOverTime = magicUnicornPS.emission.rateOverTime.constant;
        bonusUnicornRateOverTime = bonusUnicornPS.emission.rateOverTime.constant;
        debuffUnicornRateOverTime = debuffUnicornPS.emission.rateOverTime.constant;
        spellUnicornRateOverTime = spellUnicornPS.emission.rateOverTime.constant;
        tpruUnicornRateOverTime = tpruUnicornPS.emission.rateOverTime.constant;

        ClearEmissionTime(babyAndCommonUnicornPS);
        ClearEmissionTime(magicUnicornPS);
        ClearEmissionTime(bonusUnicornPS);
        ClearEmissionTime(debuffUnicornPS);
        ClearEmissionTime(spellUnicornPS);
        ClearEmissionTime(tpruUnicornPS);

        livePS = new ParticleSystem[TOTAL_PS];
        livePSTime = new float[TOTAL_PS];
    }

    public void ManualFixedUpdate()
    {
        for (int i = 0; i < TOTAL_PS; i++)
        {
            if (livePS[i] != null)
            {
                livePSTime[i] += Time.fixedDeltaTime;
                if (livePSTime[i] >= END_PS_TIME)
                {
                    ClearEmissionTime(livePS[i]);
                    livePS[i] = null;
                }
            }
        }
    }

    public void ActivateCardEffect(CardTypeEnum cardType, in Vector3 targetPos)
    {
        byte cardTypeRaw = (byte)cardType;
        SendCustomNetworkEvent(
            NetworkEventTarget.All, nameof(NetAll_ActivateCardEffect),
            targetPos, cardTypeRaw);
    }

    [NetworkCallable]
    public void NetAll_ActivateCardEffect(Vector3 pos, byte cardTypeRaw1)
    {
        var cardType = (CardTypeEnum)cardTypeRaw1;

        if (cardType == CardTypeEnum.BabyUnicorn || cardType == CardTypeEnum.BasicUnicorn)
        {
            SetEmissionTime(babyAndCommonUnicornPS, babyAndCommonUnicornRateOverTime, pos);
            livePS[0] = babyAndCommonUnicornPS;
            livePSTime[0] = 0f;
        }
        else if (cardType == CardTypeEnum.MagicalUnicorn)
        {
            SetEmissionTime(magicUnicornPS, magicUnicornRateOverTime, pos);
            livePS[1] = magicUnicornPS;
            livePSTime[1] = 0f;
        }
        else if (cardType == CardTypeEnum.Magic)
        {
            SetEmissionTime(spellUnicornPS, spellUnicornRateOverTime, pos);
            livePS[2] = spellUnicornPS;
            livePSTime[2] = 0f;
        }
        else if (cardType == CardTypeEnum.Upgrade)
        {
            SetEmissionTime(bonusUnicornPS, bonusUnicornRateOverTime, pos);
            livePS[3] = bonusUnicornPS;
            livePSTime[3] = 0f;
        }
        else if (cardType == CardTypeEnum.Downgrade)
        {
            SetEmissionTime(debuffUnicornPS, debuffUnicornRateOverTime, pos);
            livePS[4] = debuffUnicornPS;
            livePSTime[4] = 0f;
        }
        else if (cardType == CardTypeEnum.Instant)
        {
            SetEmissionTime(tpruUnicornPS, tpruUnicornRateOverTime, pos);
            livePS[5] = tpruUnicornPS;
            livePSTime[5] = 0f;
        }
    }

    private void ClearEmissionTime(ParticleSystem ps)
    {
        var emission = ps.emission;
        var rateOverTime = emission.rateOverTime;
        if (rateOverTime.constant != 0f)
        {
            rateOverTime.constant = 0f;
            emission.rateOverTime = rateOverTime;
        }
    }

    private void SetEmissionTime(ParticleSystem ps, float rateOverTimeValue, in Vector3 pos)
    {
        ps.transform.position = pos;

        var emission = ps.emission;
        var rateOverTime = emission.rateOverTime;
        if (rateOverTime.constant != rateOverTimeValue)
        {
            rateOverTime.constant = rateOverTimeValue;
            emission.rateOverTime = rateOverTime;
        }
    }

}
