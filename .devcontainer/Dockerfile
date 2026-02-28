FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /workspace

RUN apt-get update && apt-get install -y \
    git \
    curl \
    nano \
    unzip \
    iputils-ping \
    procps \
    && rm -rf /var/lib/apt/lists/*