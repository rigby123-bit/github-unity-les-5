using UnityEngine;

public class ScoreCalculator : MonoBehaviour
{
    private int scoreTeamA = 0;
    private int scoreTeamB = 0;

    void Start()
    {
        // Test: bij start alvast wat punten toevoegen
        AddPoints("A", 5);
        AddPoints("B", 3);

        Debug.Log("Score Team A: " + GetScore("A"));
        Debug.Log("Score Team B: " + GetScore("B"));
        Debug.Log("Huidige winnaar: " + GetWinner());
    }

    void Update()
    {
        // A toets = punten toevoegen aan Team A
        if (Input.GetKeyDown(KeyCode.A))
        {
            AddPoints("A", 1);
            Debug.Log("Team A scoort! Nieuwe score: " + GetScore("A"));
        }

        // B toets = punten toevoegen aan Team B
        if (Input.GetKeyDown(KeyCode.B))
        {
            AddPoints("B", 1);
            Debug.Log("Team B scoort! Nieuwe score: " + GetScore("B"));
        }

        // W toets = winnaar checken
        if (Input.GetKeyDown(KeyCode.W))
        {
            Debug.Log("De winnaar is: " + GetWinner());
        }

        // R toets = reset scores
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetScores();
            Debug.Log("Scores gereset!");
        }
    }

    public void AddPoints(string team, int points)
    {
        if (team == "A")
            scoreTeamA += points;
        else if (team == "B")
            scoreTeamB += points;
        else
            Debug.LogWarning("Onbekend team: " + team);
    }

    public int GetScore(string team)
    {
        if (team == "A")
            return scoreTeamA;
        else if (team == "B")
            return scoreTeamB;
        else
            return -1; // Ongeldig team
    }

    public string GetWinner()
    {
        if (scoreTeamA > scoreTeamB)
            return "Team A";
        else if (scoreTeamB > scoreTeamA)
            return "Team B";
        else
            return "Gelijkspel";
    }

    public void ResetScores()
    {
        scoreTeamA = 0;
        scoreTeamB = 0;
    }
}