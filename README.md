# Idea

-   We install AltTester.
-   We install AltTester package in Unity.
-   We make a new NUnit project (that would be the standalone Git repo).
-   We create a test .cs file/s, that contain the test cases.
    -   The required test cases are simple and we have just a single
        \"page\", so the POM (Page Object Model) pattern would be an
        overkill here. But for more complex use cases it would simplify
        and make more reusable the API.
-   We import the alt tester in that .cs file.
-   We create our test class in the file.
    -   In the class we specify the required test cases.
        -   Those are just methods with \[Test\] descriptor above them
            to inform the NUnit.
-   In AltTester community version we can only connect to a single app
    so settings should work fine, but if any changes are performed, we
    press restart to establish the connection.
    -   It should be safe to recompile only the Unity project upon the
        changes as the test assembly is separate.
-   We run the test/s and observe if they passed or failed.

# Setup

-   The basics are described here:
    <https://alttester.com/docs/sdk/latest/pages/get-started.html>
    -   Any issues like having to modify the Unity project packages
        manifest file for installation by adding the newtonsoft and new
        input and editor coroutine support is described there.

## Unity

-   We download the AltTester unity package, and install it in Unity so
    that we can instrument the app.

## We install the dotnet

-   So that we can use NUnit.

## AltTester

-   We run the AltTester Desktop and the instrumented app, they
    communicate over a socket connection.
    -   If we don\'t run the desktop version, we can just do this on
        command line.

``` {.bash .numberLines org-language="sh" startFrom=""}
dotnet test
```

-   For the Desktop version we compile the test project into a DLL (this
    below should work).

``` {.bash .numberLines org-language="sh" startFrom=""}
dotnet build
```

-   Then we can just load the DLL in the UI, choose tests and enjoy! 😃

# The test

## I obviously didn\'t run this, but here is an example test file with the required test cases

-   I tried to be thorough, and make sure that the button is enabled
    otherwise just testing interact-ability may be misleading. As well
    as checked not only if the value of the counter variable increase,
    but also if the change was displayed too.

``` {.csharp .numberLines startFrom=""}
using NUnit.Framework;
// We use these includes because we run the tests from a stand-alone project, in Unity we would do
// AltTesterUnitySdk.
using AltTester.AltTesterSdk;
using AltTester.AltTesterSdk.Driver;

namespace SubmitButtonTests
{
    public class SubmitTests
    {
        private AltDriver altDriver;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            altDriver = new AltDriver();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            altDriver.Stop();
        }

        [SetUp]
        public void SetUp()
        {
            altDriver.LoadScene("SampleScene");
        }

        // Test where the count button is interactable.
        [Test]
        public void SubmitButton_IsEnabledAndInteractable()
        {
            var submitButton = altDriver.FindObject(By.NAME, "SubmitButton");

            // We test if button is enabled; if it is not, no need to check if it's interactable.
            bool isEnabled = submitButton.GetComponentProperty<bool>("UnityEngine.UI.Button", "enabled");
            bool isInteractable = submitButton.GetComponentProperty<bool>("UnityEngine.UI.Button", "interactable");

            Assert.IsTrue(isEnabled, "Submit button component should be enabled.");
            Assert.IsTrue(isInteractable, "Submit button should be interactable.");
        }

        // Test where the count value is increased when the button is pressed.
        [Test]
        public void SubmitButton_IncreasesCountAndUpdatesText()
        {
            var submitButton = altDriver.FindObject(By.NAME, "SubmitButton");
            var countText = altDriver.FindObject(By.NAME, "Count");

            int initialCount = submitButton.GetComponentProperty<int>("Submit", "count");
            string initialText = countText.GetText();

            submitButton.Tap();

            // On heavier tests or if animations are involved we could use "altDriver.WaitUntil" for
            // example, but for this simple project I think it's fine to check right away.
            int newCount = submitButton.GetComponentProperty<int>("Submit", "count");
            string newText = countText.GetText();

            // We stay defensive and check if both the value increased and the text changed.
            Assert.Greater(newCount, initialCount, "Count value should be greater after button click.");
            Assert.AreEqual(newCount.ToString(), newText, "Text should match updated count value.");
        }

        // Test where the count value is exactly 10 after pressing button 10 times.
        [Test]
        public void SubmitButton_CountAndTextAreTenAfterTenClicks()
        {
            var submitButton = altDriver.FindObject(By.NAME, "SubmitButton");
            var countText = altDriver.FindObject(By.NAME, "Count");

            // I hope this works well in practice, perhaps Unity won't like 10 clicks scheduled
            // immediately.
            for (int i = 0; i < 10; i++)
            {
                submitButton.Tap();
            }

            int finalCount = submitButton.GetComponentProperty<int>("Submit", "count");
            string finalText = countText.GetText();

            // Again stay defensive and check both.
            Assert.AreEqual(10, finalCount, "Count value should be 10 after 10 clicks.");
            Assert.AreEqual("10", finalText, "Text should display '10' after 10 clicks.");
        }
    }
}

```
