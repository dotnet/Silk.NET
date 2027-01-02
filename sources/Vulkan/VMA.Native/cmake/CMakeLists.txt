cmake_minimum_required(VERSION 3.28)
project(vulkan_memory_allocator LANGUAGES CXX)

# Vulkan
add_library(vulkan_headers INTERFACE)
target_include_directories(vulkan_headers INTERFACE ${VULKAN_HEADERS_SOURCE}/include)

# VMA
add_library(vulkan_memory_allocator SHARED)
set_target_properties(vulkan_memory_allocator
    PROPERTIES
        CXX_STANDARD 23
        OUTPUT_NAME "vma"
)

if(BUILD_SHARED_LIBS)
    target_compile_definitions(vulkan_memory_allocator PRIVATE VMA_STATIC_VULKAN_FUNCTIONS=0)
    target_compile_definitions(vulkan_memory_allocator PRIVATE VMA_DYNAMIC_VULKAN_FUNCTIONS=1)
else()
    target_compile_definitions(vulkan_memory_allocator PRIVATE VMA_STATIC_VULKAN_FUNCTIONS=1)
    target_compile_definitions(vulkan_memory_allocator PRIVATE VMA_DYNAMIC_VULKAN_FUNCTIONS=0)
endif()

file(GLOB sources CONFIGURE_DEPENDS src/*.cpp)
target_sources(vulkan_memory_allocator PRIVATE ${sources})
target_include_directories(vulkan_memory_allocator PRIVATE ${VULKAN_MEMORY_ALLOCATOR_SOURCE}/include)

target_link_libraries(vulkan_memory_allocator PRIVATE vulkan_headers)
