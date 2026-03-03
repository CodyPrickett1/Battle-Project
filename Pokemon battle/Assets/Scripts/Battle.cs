using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Battle : MonoBehaviour
{

    public string playerchoice; // showing what was selected
    public string apponentchoice;

    public float playerHealth = 100;
    public float enemyHealth = 100;
    public float playerPoisonCountdown = 0;
    public float enemyPoisonCountdown = 0;

    public bool hasGameStarted = false;

    public TextMeshProUGUI playerChoiceSelectedText; //this will be our text

    // Start is called before the first frame update
    void Start()
    {
    StartGame();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)&& hasGameStarted == false)
        {
        hasGameStarted = true;
            Debug.Log("Game Has Started");
            if (playerChoiceSelectedText != null)
            {
                playerChoiceSelectedText.text = "Game Has Started";
            }
        }
        else if (hasGameStarted == false)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log("You chose Attack");
            playerchoice = "Attack";
            // Generate the Apponent choice
            GenerateChoice();
            CheckRound();
            CheckForGameOver();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Debug.Log("You chose Defend");
            playerchoice = "Defend";
            // Generate the Apponent choice
            GenerateChoice();
            CheckRound();
            CheckForGameOver();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Debug.Log("You chose Poison");
            playerchoice = "Poison";
            // Generate the Apponent choice
            GenerateChoice();
            CheckRound();
            CheckForGameOver();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Debug.Log("You chose Heal");
            playerchoice = "Heal";
            // Generate the Apponent choice
            GenerateChoice();
            CheckRound();
            CheckForGameOver();
        }


    }

    public void PlayerChoiceAttack()
    {
        if (hasGameStarted == false)
        {
            return;
        }
        Debug.Log("You chose Attack");
        playerchoice = "Attack";
        // Generate the Apponent choice
        GenerateChoice();
        CheckRound();
        CheckForGameOver();
    }

        public void PlayerChoiceDefend()
    {
        if (hasGameStarted == false)
        {
            return;
        }
        Debug.Log("You chose Defend");
        playerchoice = "Defend";
        // Generate the Apponent choice
        GenerateChoice();
        CheckRound();
        CheckForGameOver();
    }

        public void PlayerChoicePoison()
    {
        if (hasGameStarted == false)
        {
            return;
        }
        Debug.Log("You chose Poison");
        playerchoice = "Poison";
        // Generate the Apponent choice
        GenerateChoice();
        CheckRound();
        CheckForGameOver();
    }

    public void PlayerChoiceHeal()
    {
        if (hasGameStarted == false)
        {
            return;
        }
        Debug.Log("You chose Heal");
        playerchoice = "Heal";
        // Generate the Apponent choice
        GenerateChoice();
        CheckRound();
        CheckForGameOver();
    }

    public void StartGame()
    {
        Debug.Log("welcome to Battle");
        Debug.Log("press space to begin Battle");
        Debug.Log("press 1 to Attack");
        Debug.Log("press 2 to Defend");
        Debug.Log("press 3 to Poison");
        Debug.Log("press 4 to Heal");
        Debug.Log("press space to Lock in");
    }

    public void GenerateChoice()
    {
       
            int playerRandomNumber = Random.Range(0, 3);
            int apponentRandomNumber = Random.Range(0, 3);

            if (apponentRandomNumber == 0)
            {
                Debug.Log("Apponent chose Attack");
                apponentchoice = "Attack";
            }
            else if (apponentRandomNumber == 1)
            {
                Debug.Log("Apponent chose Defend");
                apponentchoice = "Defend";
            }
            else if (apponentRandomNumber == 2)
            {
                Debug.Log("Apponent chose Poison");
                apponentchoice = "Poison";
            }
            else      
            {
            Debug.Log("Apponent chose Heal");
            apponentchoice = "Heal";
            }


    }

    public void CheckRound()
    {
       

        if (apponentchoice == "Attack" && playerchoice == "Defend")
        {
            Debug.Log("enemy Attacked!");
            Debug.Log("You Defended the Attack!");
            playerHealth = playerHealth - Random.Range(3, 10);
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Attack" && playerchoice == "Attack")
        {
            Debug.Log("Both Players Attacked!");
            playerHealth = playerHealth - Random.Range(5, 25);
            enemyHealth = enemyHealth - Random.Range(5, 25);
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Attack" && playerchoice == "Poison")
        {
            Debug.Log("enemy Attacked!");
            Debug.Log("You Poisoned the Enemy!");
            enemyPoisonCountdown = 5;
            playerHealth = playerHealth - Random.Range(5, 25);

            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Attack" && playerchoice == "Heal")
        {
            Debug.Log("enemy Attacked!");
            Debug.Log("You Healed Yourself!");
            playerHealth = playerHealth + Random.Range(5, 25);
            playerHealth = playerHealth - Random.Range(5, 25);
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Defend" && playerchoice == "Attack")
        {
            Debug.Log("You Attacked!");
            Debug.Log("Enemy Defended the Attack!");
            enemyHealth = enemyHealth - Random.Range(3, 10);
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Defend" && playerchoice == "Poison")
        {
            Debug.Log("You Poisoned the Enemy!");
            Debug.Log("Enemy could not Defend agains the Poison!");
            enemyPoisonCountdown = 5;
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Defend" && playerchoice == "Heal")
        {
            Debug.Log("You Healed Yourself!");
            Debug.Log("Enemy Defended against nothing!");
            playerHealth = playerHealth + Random.Range(5, 25);
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth); 
            CheckForPoison();
        }
        else if (apponentchoice == "Poison" && playerchoice == "Attack")
        {
            Debug.Log("enemy Poisoned you!");
            Debug.Log("You Attacked the Enemy!");
            playerPoisonCountdown = 4;
            enemyHealth = enemyHealth - Random.Range(5, 25);
            
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Poison" && playerchoice == "Defend")
        {
            Debug.Log("enemy Poisoned you!");
            Debug.Log("You could not Defend agains the Poison!");
            playerPoisonCountdown = 4;
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Poison" && playerchoice == "Poison")
        {
            Debug.Log("Both Players Poisoned each other!");
            playerPoisonCountdown = 4;
            enemyPoisonCountdown = 5;
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Poison" && playerchoice == "Heal")
        {
            Debug.Log("enemy Poisoned you!");
            Debug.Log("You Healed Yourself!");
            playerPoisonCountdown = 4;
            playerHealth = playerHealth + Random.Range(5, 25);
           
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Heal" && playerchoice == "Attack")
        {
            Debug.Log("You Attacked the Enemy!");
            Debug.Log("Enemy Healed themselves!");
            playerHealth = playerHealth - Random.Range(5, 25);
            enemyHealth = enemyHealth + Random.Range(5, 25);
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Heal" && playerchoice == "Defend")
        {
            Debug.Log("Enemy Healed themselves!");
            Debug.Log("You Defended against nothing!");
            enemyHealth = enemyHealth + Random.Range(5, 25);
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Heal" && playerchoice == "Poison")
        {
            Debug.Log("You Poisoned the Enemy!");
            Debug.Log("Enemy Healed themselves!");
            enemyHealth = enemyHealth + Random.Range(5, 25);
            enemyPoisonCountdown = 5;
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Heal" && playerchoice == "Heal")
        {
            Debug.Log("Both Players Healed themselves!");
            playerHealth = playerHealth + Random.Range(5, 25);
            enemyHealth = enemyHealth + Random.Range(5, 25);
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else if (apponentchoice == "Defended" && playerchoice == "Defended")
        {
            Debug.Log("Both Players Defended against nothing!");
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
        else
        {
            Debug.Log("Nothing happend");
            Debug.Log("Players Health is: " + (int)playerHealth);
            Debug.Log("Apponents Health is: " + (int)enemyHealth);
            CheckForPoison();
        }
    }
    public void CheckForPoison()
    {
        if (playerPoisonCountdown > 0)
        {
            playerHealth = playerHealth - Random.Range(3, 10);
            playerPoisonCountdown--;
            Debug.Log("Player is Poisoned! Health is now: " + (int)playerHealth);
        }
        if (enemyPoisonCountdown > 0)
        {
            enemyHealth = enemyHealth - Random.Range(3, 10);
            enemyPoisonCountdown--;
            Debug.Log("Enemy is Poisoned! Health is now: " + (int)enemyHealth);
        }
    }

    public void CheckForGameOver()
    {
        if (playerHealth <= 0)
        {
            Debug.Log("You Win!");
            return;
        }
        if (enemyHealth <= 0)
        {
            Debug.Log("You Lose!");
            return;
        }
    }


}
