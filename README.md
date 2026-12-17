# Câmera em .NET MAUI — estudo

App de estudo que usa a câmera do dispositivo com **.NET MAUI (.NET 9)** e o **CommunityToolkit.Maui.Camera**.

## O que o app faz

- Lista as câmeras disponíveis no aparelho
- Troca entre câmera frontal e traseira
- Controla o zoom até o máximo suportado pela câmera
- Captura e salva fotos

## Plataformas

Android, iOS, Mac Catalyst e Windows (a partir do mesmo projeto).

## Tecnologias

- C# / .NET MAUI (.NET 9)
- CommunityToolkit.Maui (Camera e Storage)
- XAML

## Como rodar

```bash
git clone https://github.com/Kaio-Matias/CameraEstudoNetMaui.git
cd CameraEstudoNetMaui
dotnet build -t:Run -f net9.0-android
```

Também dá para abrir a solução `Aula sobre Camera.sln` no Visual Studio e rodar num emulador ou aparelho Android.
