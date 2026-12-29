```groovy
pipeline {
    agent any

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Build') {
            steps {
                bat 'dotnet build BankCore.slnx --configuration Release'
            }
        }

        stage('Unit Tests') {
            steps {
                bat 'dotnet test tests/BankCore.UnitTests/BankCore.UnitTests.csproj --configuration Release'
            }
        }

        stage('Docker Check') {
            steps {
                bat '"C:\\Users\\hp\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\docker.exe" version'
            }
        }

        stage('Docker Build') {
            steps {
                bat '"C:\\Users\\hp\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\docker.exe" build -f src/BankCore.Api/Dockerfile -t bankcore-api:latest .'
            }
        }
    }
}
```