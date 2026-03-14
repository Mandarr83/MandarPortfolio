#!/usr/bin/env bash
# ─── Render.com Start Script ───
# This script runs the published .NET application

export DOTNET_ROOT=/opt/dotnet
export PATH=$PATH:/opt/dotnet

echo "Starting Mandar Portfolio on port $PORT..."
cd /opt/render/project/src/publish
dotnet MandarPortfolio.API.dll
