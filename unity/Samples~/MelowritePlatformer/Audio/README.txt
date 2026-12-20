Spooky

Keep Spooky.melo beside its Samples, Soundfonts, and Impulses folders.
Download the runtime for your engine from https://www.melowrite.org/middleware.

Unity: extract Melowrite-Unity.zip. In Package Manager, choose Add package from
disk and select Melowrite/package.json. Add this project folder under Assets
and assign the .melo file to a MeloSource component.

C/C++: include melo.h and ship Melowrite.Core.dll beside your executable.
C#: reference Melowrite.Middleware.dll and Melowrite.Core.dll, and copy all
included runtime DLLs beside your executable.
See the runtime's README for initialization and audio output.
