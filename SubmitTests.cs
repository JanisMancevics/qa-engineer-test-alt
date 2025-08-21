using NUnit.Framework;
// We use these includes because we run the tests from a stand-alone project, in Unity we would do
// AltTesterUnitySdk.
using AltTester.AltTesterSDK.Driver;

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
            bool isEnabled = submitButton.GetComponentProperty<bool>("UnityEngine.UI.Button", "enabled", "UnityEngine.UI");
            // We are working with simple data types so we don't have to worry about the serialization depth, but we could specify it at the end.
            bool isInteractable = submitButton.GetComponentProperty<bool>("UnityEngine.UI.Button", "interactable", "UnityEngine.UI");

            Assert.That(isEnabled, Is.True, "Submit button component should be enabled.");
            Assert.That(isInteractable, Is.True, "Submit button should be interactable.");
        }

        // Test where the count value is increased when the button is pressed.
        [Test]
        public void SubmitButton_IncreasesCountAndUpdatesText()
        {
            var submitButton = altDriver.FindObject(By.NAME, "SubmitButton");
            var countText = altDriver.FindObject(By.NAME, "Count");

            int initialCount = submitButton.GetComponentProperty<int>("Submit", "count", "Assembly-CSharp");
            string initialText = countText.GetText();

            submitButton.Tap();

            // On heavier tests or if animations are involved we could use "altDriver.WaitUntil" for
            // example, but for this simple project I think it's fine to check right away.
            int newCount = submitButton.GetComponentProperty<int>("Submit", "count", "Assembly-CSharp");
            string newText = countText.GetText();

            // We stay defensive and check if both the value increased and the text changed.
            Assert.That(newCount, Is.GreaterThan(initialCount), "Count value should be greater after button click.");
            Assert.That(newCount.ToString(), Is.EqualTo(newText), "Text should match updated count value.");
        }

        // Test where the count value is exactly 10 after pressing button 10 times.
        [Test]
        public void SubmitButton_CountAndTextAreTenAfterTenClicks()
        {
            var submitButton = altDriver.FindObject(By.NAME, "SubmitButton");
            var countText = altDriver.FindObject(By.NAME, "Count");

            // This is a good example that is easy to do in code, but would be impossible when generating tests in UI. Unity does manage to pick up all 10 clicks/taps. 
            // But for a more realistic test we may want to to introduce some randomization in timing when presses occur.
            for (int i = 0; i < 10; i++)
            {
                submitButton.Tap();
            }

            int finalCount = submitButton.GetComponentProperty<int>("Submit", "count", "Assembly-CSharp");
            string finalText = countText.GetText();

            // Again stay defensive and check both.
            Assert.That(finalCount, Is.EqualTo(10), "Count value should be 10 after 10 clicks.");
            Assert.That(finalText, Is.EqualTo("10"), "Text should display '10' after 10 clicks.");
        }
    }
}
