#Menggunakan image resmi ASP.NET Core 6.0 sebagai base image untuk runtime
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base

#Menetapkan Work Directory di dalam container ke /app
WORKDIR /app

#Membuka port 5000 dan 5001
EXPOSE 5000
EXPOSE 5001

#Menggunakan image SDK .NET 6.0 untuk membangun aplikasi
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
#Menetapkan work directory ke /src
WORKDIR /src

#Menyalin file solution dan file proyek ke dalam container
COPY AdIns.Template.sln . 
COPY AdIns.Template.API/AdIns.Template.API.csproj AdIns.Template.API/
COPY AdIns.Template.BusinessService/AdIns.Template.BusinessService.csproj AdIns.Template.BusinessService/
COPY AdIns.Template.Common/AdIns.Template.Common.csproj AdIns.Template.Common/
COPY AdIns.Template.DataAccess/AdIns.Template.DataAccess.csproj AdIns.Template.DataAccess/
COPY AdIns.Template.DataModel/AdIns.Template.DataModel.csproj AdIns.Template.DataModel/
COPY AdIns.Template.DTO/AdIns.Template.DTO.csproj AdIns.Template.DTO/
COPY AdIns.Template.Interface/AdIns.Template.Interface.csproj AdIns.Template.Interface/
COPY AdIns.Template.QueryPaging/AdIns.Template.QueryPaging.csproj AdIns.Template.QueryPaging/
#Menyalin file konfigurasi NuGet di dalam container
#COPY NuGet.config /root/.nuget/NuGet/NuGet.Config

#Menambahkan sumber NuGet khusus untuk restore dependensi
RUN dotnet nuget add source "http://r3app-server:5500/v3/index.json" -n AdInsNET5
RUN dotnet nuget add source "http://r3app-server:5400/v3/index.json" -n AdInsNET6

#Menyalin seluruh kode sumber ke dalam container
COPY . .

#Menginstal Entity Framework (EF) Core CLI tool secara global
RUN dotnet tool install --global dotnet-ef --version 6.0.16
#Menambahkan path ke direktori tools ke dalam PATH environment variable
ENV PATH="${PATH}:/root/.dotnet/tools"

#Membangun project dalam mode Release dan menempatkan output ke /app/build
WORKDIR "/src/AdIns.Template.API"
RUN dotnet build -c Release -o /app/build

#Mempublikasikan aplikasi dalam mode Release dan menempatkan output ke /app/publish
FROM build AS publish
WORKDIR /src/AdIns.Template.API
RUN dotnet publish -c Release -o /app/publish

#Menggunakan image runtime ASP.NET Core 6.0 untuk final stage
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
#Menetapkan direktori kerja ke /app
WORKDIR /app

#Menyalin hasil publish dari stage sebelumnya ke direktori kerja saat ini
COPY --from=publish /app/publish .

#Memastikan file AdIns.Template.API.dll ada dengan menampilkan daftar file di /app
RUN ls -l /app

#Menjalankan aplikasi dengan menjalankan perintah dotnet pada file DLL
ENTRYPOINT ["dotnet", "/app/AdIns.Template.API.dll"]