#!/bin/bash

# Realms of Calder - Unity Build Script
# This script automates the build process for different platforms

# Configuration
PROJECT_NAME="RealmsOfCalder"
BUILD_DIR="Builds"
UNITY_VERSION="2022.3.21f1"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${GREEN}=== Realms of Calder Build Script ===${NC}"

# Check if Unity is installed
if ! command -v unity-hub &> /dev/null; then
    echo -e "${RED}Unity Hub not found. Please install Unity Hub first.${NC}"
    exit 1
fi

# Create build directory
mkdir -p $BUILD_DIR

# Function to build for a specific platform
build_platform() {
    local platform=$1
    local extension=$2
    local build_name="${PROJECT_NAME}_${platform}"
    
    echo -e "${YELLOW}Building for ${platform}...${NC}"
    
    # Build command for Unity
    unity-hub -- --batchmode \
        -quit \
        -projectPath . \
        -buildTarget $platform \
        -logFile build_${platform}.log \
        -executeMethod BuildScript.BuildGame \
        -buildPath $BUILD_DIR/$build_name.$extension
    
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✓ ${platform} build completed successfully!${NC}"
        echo -e "Build location: ${BUILD_DIR}/${build_name}.${extension}"
    else
        echo -e "${RED}✗ ${platform} build failed!${NC}"
        echo -e "Check build_${platform}.log for details"
        return 1
    fi
}

# Build for different platforms
echo -e "${YELLOW}Starting builds...${NC}"

# Windows build
build_platform "StandaloneWindows64" "exe"

# macOS build
build_platform "StandaloneOSX" "app"

# Linux build
build_platform "StandaloneLinux64" "x86_64"

echo -e "${GREEN}=== Build Process Complete ===${NC}"
echo -e "All builds are located in the ${BUILD_DIR} directory"
echo -e "Check individual log files for detailed build information" 