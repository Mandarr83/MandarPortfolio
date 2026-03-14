#!/usr/bin/env bash
# ─── Render.com Build Script ───
# This script runs during Render's build phase
# It installs .NET 8 SDK and publishes the project

set -e  # Exit on any error

echo "========================================="
echo "  Installing .NET 8 SDK..."
echo "========================================="

# Download and install .NET 8 SDK
curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 8.0 --install-dir /opt/dotnet

# Set PATH so dotnet commands work
export DOTNET_ROOT=/opt/dotnet
export PATH=$PATH:/opt/dotnet

# Verify installation
dotnet --version

echo "========================================="
echo "  Restoring NuGet packages..."
echo "========================================="
dotnet restore MandarPortfolio.API/MandarPortfolio.API.csproj

echo "========================================="
echo "  Publishing application..."
echo "========================================="
dotnet publish MandarPortfolio.API/MandarPortfolio.API.csproj \
    -c Release \
    -o /opt/render/project/src/publish

echo "========================================="
echo "  Build completed successfully!"
echo "========================================="
