Simple C++ project build system using JSON file as configuration.<br>
Written mostly for personal use, bacause CMake scares me.<br>
<br>
Json config file must be named BuildConfig.json and needs to be placed in the same directory as ProjectBuilder.exe<br>
<br>

Requiered Json fields:<br>
{<br>
    "Sources":[]  ---Path to directories with source files<br>
    "CppVersion":""---C++ version nummer string<br>
    "OutPath":""---Output directory path<br>
    "OutputType":""---Output file extension ("exe"/"dll")<br>
    "Name":""--Output file name<br>
}<br>