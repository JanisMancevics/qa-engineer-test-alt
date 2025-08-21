# Prerequisite

### Microsoft Windows 10 or 11
- https://www.microsoft.com/lv-lv/software-download/windows10

### .NET (version >= 9.0.304, older versions might work too)
-  https://dotnet.microsoft.com/en-us/download/dotnet
- You can simply open the .cs file in VS Code and it will offer to install C# tools and .NET
- You will also need NUnit and AltDriver, NUnit should already be provided by installing other prerequisites (how to look for version information and resolve any installation issues is described in the Setup Guide below), instructions on how to add AltDriver are below in Setup Guide.

### AltTester® Community edition (version >= 2.2.4 , you can also upgrade to Pro version trial)
- https://alttester.com/downloads/

### Unity (version 2022.3.62f1, but newer should work too)
- https://unity.com/releases/editor/archive
- During installation you should install Visual Studio with Unity C# development support.

### AltTester® Unity SDK (version >= 2.2.4)
- https://alttester.com/downloads/
- When installing AltTester Desktop you will be informed to install this and how, more info in the guide below.
- Also when installing choose Windows as the platform.

### Recommended: Git (version 2.51.0.windows.1 much older and newer should work too)
- https://git-scm.com/downloads

### Recommended: Visual Studio Code (version >= 1.103.1, older might work too)
- https://code.visualstudio.com/
- It will simplify the code writing, running and inspection.
  
<br>

# Setup guide

### Install and register the prerequisite software.

- TLDR (Made a short video (https://drive.google.com/file/d/1uUKTagNRCjzRljnwERC7FwzGShah4EXS/view?usp=sharing) on the process after the prerequisites are installed and set up).
  - Perform changes in the game.
  - Prepare the instrumented build.
  - Run tests successfully.
  - Modify a test case.
  - Rebuild tests.
  - Run tests, observe the modified test case failing.

### To install AltTester® Unity SDK (so that we can make Instrumented builds that AltTester can connect to)
- Git clone or download a .zip and open this project in Unity: https://github.com/Estoty/qa-engineer-test
```
git clone https://github.com/Estoty/qa-engineer-test.git
```
-  After the project has successfully opened in Unity top menu choose: Assets->Import Package->Custom Package
- Accept the import. (The import will happen, but the compilation of the new code most likely will fail)
- To compile the new code you must modify the Packages/manifest.json file, as described here: https://alttester.com/docs/sdk/latest/pages/get-started.html
- So the bottom of your manifest file should look something like this (notice the 3 new additions)
  - "com.unity.nuget.newtonsoft-json": "3.1.0" (for our simple project we are mostly interested in this)
  - "com.unity.editorcoroutines": "1.0.0"
  - "testables": ["com.unity.inputsystem"]
```
    "com.unity.modules.wind": "1.0.0",
	"com.unity.nuget.newtonsoft-json": "3.1.0",
    "com.unity.modules.xr": "1.0.0",
	"com.unity.editorcoroutines": "1.0.0"
  },
  "testables": ["com.unity.inputsystem"]
}
```
- Now the new code should compile and there should be a new entry in the Unity's top menu.
-  Click on the new: AltTester® -> AltTester® Editor
-  In the editor window set these settings (as recommended here: https://alttester.com/docs/sdk/latest/pages/get-started.html):
    - Open the AltTester® Editor window from Unity Editor -> AltTester® -> AltTester® Editor
    - In the Build Settings section set AltTester® Port to 13000
    - In the Scene Manager section select the scenes you want to include in your build
    - In the Platform section select desired platform and set the path to where you want to save the build
    - Press “Build Only” to instrument the app or “Build & Run” to start your instrumented app after the build succeeded
    - Check the console to see if the build was successful.

<img src="images/alttester_editor.png" alt="Alt text" width="500"/>

- Don't forget to also open File->Build Settings in the Unity top menu.
- And in this window click the checkbox to the left of the Scenes/SampleScene

<img src="images/unity_build.png" alt="Alt text" width="500"/>

- Again, this link: https://alttester.com/docs/sdk/latest/pages/get-started.html has a lot of useful information as when to for example uncheck the Development build etc.
- After you have performed successfully these steps you are ready to create Instrumented build.
  - If for some reason build buttons error in AltTester® Editor. You will have to hit the "Build" button in this window after any game code changes (But you don't have to rebuild tests if the game changes, more on that later). This though should not be necessary when everything is set up.
- Then after (if anything) you have built the app from the Build Settings window you can go back to AltTester® -> AltTester® Editor
- There just press what is desired either "Build Only" or "Build & Run", the new instrumented binary will be placed in the specified "Build Location".

<img src="images/alttester_editor_build.png" alt="Alt text" width="500"/>

### After we have instrumented build, we can use this repo.
- Clone this repository (or download the zip)
```
git clone https://github.com/JanisMancevics/qa-engineer-test-alt.git
```
- Open the folder in Windows Explorer and type cmd in the address bar.
- To be sure that you have to dotnet working correctly you can execute:
```
dotnet --version
```
- If the version number is printed successfully we can proceed at testing our project.
- If after performing requisite above for some reason you still don't have NUnit on your system you can read more here: https://docs.nunit.org/articles/nunit/getting-started/installation.html
- You can check relevant package versioning information (such as nunit and altdriver) in the file: qa-engineer-test-alt.csproj, it will look like below:
```
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <RootNamespace>qa_engineer_test_alt</RootNamespace>
    <LangVersion>latest</LangVersion>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="AltTester-Driver" Version="2.2.5" />
    <PackageReference Include="coverlet.collector" Version="6.0.2" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" />
    <PackageReference Include="NUnit" Version="4.2.2" />
    <PackageReference Include="NUnit.Analyzers" Version="4.4.0" />
    <PackageReference Include="NUnit3TestAdapter" Version="4.6.0" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>

</Project>

```

### Now when everything is ready let's test our app.
(If Windows firewall dialogue windows appear, just accept the connection to be passed through)
- Launch the AltTester® Desktop app.
- Launch the instrumented build.
-  In the app you should now see a green AltTester panel that should say: Connected to AltTester® Server on 127.0.0.1:13000

<img src="images/green_in_unity_panel.png" alt="Alt text" width="300"/>

-  And if you return to the AltTester® Desktop you should see now app listed.

<img src="images/alttester_desktop.png" alt="Alt text" width="300"/>

- After that is done, go to the "qa-engineer-test-alt" repo that you just cloned.
- Type cmd in the address bar to open the Windows command prompt window.
- In the command prompt window type (and press enter after):
```
dotnet test
```
- Observe the test progress and results being displayed in the command prompt.
  - If for some unknown reason the NUnit project is corrupted or AltDriver isn't somehow detected, you can generate a new NUnit project and add AltDriver with this:
```
dotnet new nunit
dotnet add package AltTester-Driver --version 2.2.5
```
- Observe in your instrumented build how the green panel disappears briefly and the tests are being executed.

<img src="images/nunit_dotnet_test.png" alt="Alt text" width="500"/>

#### That's it!

### But if you want to dive deeper and try to modify the test script: SubmitTests.cs
- You don't have to recompile the instrumented app (just like you don't have to recompile tests when app changes), as the compiled code lives 
in different assemblies, but you will have to recompile the nunit project, so if you modified the SubmitTest.cs (or did other changes), do this
in command prompt:
```
dotnet clean
dotnet build
dotnet test
```
- If you do a lot of small changes and don't want to run the commands every time you can do this:
```
dotnet watch test
```
- Now everytime files change the test will be rerun.

<br>

# Additional information

- When set up this seems the nicest approach, which could then be scripted, integrated in CI/CD and rapidly modified.
  - I also understand that this is what was exactly requested, so there is no need to load tests in the AltTester® Editor inside of the Unity.
- We can still click on the "Connect" button in the AltTester® Desktop while the connection is active between instrumented build and it. To view information on hierarchy, which objects belong to which assemblies and generate test code (albeit slowly and not particularly conveniently, but may be useful for a reference).
- I didn't use POM (Page Object Model) approach in the NUnit project as the test requirements were very simple and we only have one conceptual page. But it could make code more re usable and convenient to use for larger projects.
- I tried to be thorough with the test cases and left some considerations in the SubmitTests.cs file as comments.
