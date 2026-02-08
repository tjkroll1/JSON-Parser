# the minimum version this module was tested against
cmake_minimum_required(VERSION 3.8.0 FATAL_ERROR)

if (WIN32)


# include the c# utilities
include(${CMAKE_ROOT}/Modules/CSharpUtilities.cmake)


# obtain all the external libraries

set(source_files
   JSON_Base.cs
   JSON_Node.cs
   JSON_Reader.cs
   JSON_Writer.cs
)


# define all the source files for the build
set(source
${source_files}
)

csharp_set_windows_forms_properties(${form_files})

# define the library name and the project type
set(proj_name JSONParser)
add_library(${proj_name} SHARED ${source})


# set the default namespace for the project
set_target_properties(${proj_name} PROPERTIES VS_GLOBAL_ROOTNAMESPACE ${proj_name})
set(CMAKE_CSharp_FLAGS "/langversion:7")
set_target_properties(${proj_name} PROPERTIES VS_DOTNET_TARGET_FRAMEWORK_VERSION "v4.6")


# set the system references needed for the project
set_target_properties(${proj_name}
                      PROPERTIES
                      VS_DOTNET_REFERENCES
                      "System;System.Core;Microsoft.CSharp;System.Data;System.Xml"
                      )


# define all compiler defines for this project and user of this project

# define all the includes for this project and users of this project

# define all the link libraries for this project and users of this project

# add dependencies of this project on other projects

endif ()