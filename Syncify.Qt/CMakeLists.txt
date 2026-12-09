
cmake_minimum_required(VERSION 3.28)

project(SyncifyQt LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

list(PREPEND CMAKE_PREFIX_PATH
    "${CMAKE_CURRENT_SOURCE_DIR}/../deps"
)

find_package(Qt6 REQUIRED COMPONENTS Widgets)

add_library(SyncifyQt SHARED
    Bridge.cpp
)

target_link_libraries(SyncifyQt PRIVATE
    Qt6::Widgets
)

set_target_properties(SyncifyQt PROPERTIES
    OUTPUT_NAME "Syncify.Qt"
)
