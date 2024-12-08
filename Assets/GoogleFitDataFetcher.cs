using UnityEngine;
using System.Collections;

public class GoogleFitDataFetcher : MonoBehaviour
{
    private const string apiUrl = "https://www.googleapis.com/fitness/v1/users/me/dataset:aggregate";

    private IEnumerator Start()
    {
        // Set up your API key
        string apiKey = "AIzaSyCMO1rVSDEu9_diubNjFJOr-bq4-xVFwEQ"; // Replace with your API key

        // Construct the URL with the necessary parameters
        string url = apiUrl + "?key=" + apiKey;

        // Send the HTTP GET request
        WWW www = new WWW(url);
        yield return www;

        // Check for errors in the response
        if (!string.IsNullOrEmpty(www.error))
        {
            Debug.LogError("Error retrieving data: " + www.error);
            yield break;
        }

        // Process and use the retrieved data
        string responseData = www.text;
        Debug.Log("Received data: " + responseData);
    }
}
