using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VampireStudios.Systems
{
    public class UsernameChecker : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI errorText;
        [SerializeField] private GameObject signUpButton;
        [SerializeField] private GameObject signInButton;

        [SerializeField] private Toggle privacytoggle;
        public void CheckUsername()
        {
            if(gameObject.GetComponent<TMP_InputField>().text.Length < 3 || gameObject.GetComponent<TMP_InputField>().text.Length > 20 || !System.Text.RegularExpressions.Regex.IsMatch(gameObject.GetComponent<TMP_InputField>().text, @"^[a-zA-Z0-9._@-]+$")|| gameObject.GetComponent<TMP_InputField>().text.Contains(".") || gameObject.GetComponent<TMP_InputField>().text.Contains("-") ||gameObject.GetComponent<TMP_InputField>().text.Contains("_"))
            {
                errorText.text = "Username does not match requirements. Insert only letters, digits and only @ symbol. With a minimum of 3 characters and a maximum of 20";
                signInButton.GetComponent<Button>().interactable = false;
                signUpButton.GetComponent<Button>().interactable = false;
            }

            else if(!privacytoggle.isOn)
            {
                errorText.text = "";
                signInButton.GetComponent<Button>().interactable = false;
                signUpButton.GetComponent<Button>().interactable = false;
            }

            else
            {
                errorText.text = "";
                signInButton.GetComponent<Button>().interactable = true;
                signUpButton.GetComponent<Button>().interactable = true;
            }
        }
    }
}
