using UnityEngine;
using UnityEngine.UIElements;

public class CharacterSheet : MonoBehaviour
{
    [SerializeField] string charName = "noNameSet";
    [SerializeField] int profBonus = 0;
    [SerializeField] bool finWeap = false;
    [SerializeField, Range(-5, 5)] int modSTR = 0;
    [SerializeField, Range(-5, 5)] int modDEX = 0;
    private void Start()
    {
        // Calculates hit modifier
        int modBonus = 0;
        if (finWeap)
            modBonus = ChooseHigher() + profBonus;
        else
            modBonus = modSTR + profBonus;

        // Prints modifier
        if (modBonus > 0)
            Debug.Log(charName + "'s hit modifier is +" + modBonus);
        else if (modBonus < 0)
            Debug.Log(charName + "'s hit modifier is " + modBonus);
        else
            Debug.Log(charName + "'s hit modifier is 0");

        // Randomize enemy AC value and prints it
        int enemyAC = UnityEngine.Random.Range(10, 21);
        Debug.Log("The enemy's AC is " + enemyAC);

        // Simulates dice roll
        int diceRoll = UnityEngine.Random.Range(1, 21);
        if (diceRoll == 20)
            Debug.Log(charName + " rolled a NAT 20!!!");
        else
            Debug.Log(charName + " rolled a " + diceRoll);

        // Calculates hit
        int totHit = diceRoll + modBonus;
        if (diceRoll == 20)
            Debug.Log(charName + " lunges forward in lightning speed! Striking straight through the enemies body!");
        else if (totHit > enemyAC + 5)
            Debug.Log(charName + " swipes at the enemy, cleanly slashing them across the body.");
        else if (totHit >= enemyAC)
            Debug.Log(charName + " swipes at the enemy, barely hitting them on the chest.");
        else if (diceRoll == 1)
            Debug.Log(charName + " unconfidently swings their weapon, only to miss the target. Upon missing, " + charName + " body weight keeps moving forward and they faceplant into the floor.");
        else
            Debug.Log(charName + " swung their weapon, only to miss the target.");
    }

    private int ChooseHigher()
    {
        if (modSTR > modDEX)
            return modSTR;
        else
            return modDEX;
    }
}