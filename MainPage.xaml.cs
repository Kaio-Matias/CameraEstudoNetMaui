using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Primitives;
using CommunityToolkit.Maui.Storage;


namespace Aula_sobre_Camera
{
    public partial class MainPage : ContentPage
    {
        private ICameraProvider provedorCamera;

        private float zoomAtual = 1.0f;
        private float zoomMaximo = 1.0f;
        public MainPage(ICameraProvider provedorCamera)
        {
            InitializeComponent();

           this.provedorCamera = provedorCamera;
        }
        protected async override void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);

            await provedorCamera.RefreshAvailableCameras(CancellationToken.None);
        }
        private void OnCounterClicked(object? sender, EventArgs e)
        {
            if(CVCamera.SelectedCamera.Position == CameraPosition.Front)
            {
                CVCamera.SelectedCamera = provedorCamera.AvailableCameras.Where(c => c.Position == CameraPosition.Rear).FirstOrDefault();
            }
            else
            {
                CVCamera.SelectedCamera = provedorCamera.AvailableCameras.Where(c => c.Position == CameraPosition.Front).FirstOrDefault();

            }
            zoomAtual = 1.0f;
        }

        private void CVCamera_MediaCaptured(object sender, MediaCapturedEventArgs e)
        {
            if (Dispatcher.IsDispatchRequired)
            {
                Dispatcher.DispatchAsync(async ()
                =>
                {
                    try
                    {
                        using var memoriaStream = new MemoryStream();
                        await  e.Media.CopyToAsync(memoriaStream);
                        memoriaStream.Position = 0;

                        IMGCamera.Source = ImageSource.FromStream(() => new MemoryStream(memoriaStream.ToArray()));   
                        var localSalvar = await FolderPicker.Default.PickAsync(); 

                        if (localSalvar != null)
                        {
                            string nomeArquivo = $"Photo_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                            var localFinal = Path.Combine(localSalvar.Folder.Path, nomeArquivo);
                            using var ArquivoStream = File.Create(localFinal);
                            memoriaStream.Position = 0;
                            await memoriaStream.CopyToAsync(ArquivoStream);


                            await DisplayAlert("Sucesso", $"Foto salva com Sucesso", "OK");
                        }
                    }
                    catch(Exception ex)
                    {
                        await DisplayAlert("Erro", $"Ocorreu um erro ao salvar a foto: {ex.Message}", "OK");
                    }
                });


            }
            else
            {
                IMGCamera.Source = ImageSource.FromStream(() => e.Media);
            }
        }

        private async void BTNFoto_Cliked(object sender, EventArgs e)
        {
            await CVCamera.CaptureImage(CancellationToken.None);

        }
        private void BTNMais_Cliked(object sender, EventArgs e)
        {
            if (CVCamera.SelectedCamera != null)
            {
                zoomMaximo = CVCamera.SelectedCamera.MaximumZoomFactor;

                zoomAtual = Math.Min(zoomAtual + 0.1f, zoomMaximo);

                CVCamera.ZoomFactor = zoomAtual;
            }
        }
        private void BTNmenos_Cliked(object sender, EventArgs e)
        {
            if (CVCamera.SelectedCamera != null)
            {
                zoomAtual = Math.Max(zoomAtual - 0.1f, 1.0f);

                CVCamera.ZoomFactor = zoomAtual;    
            }
        }

      
    }
}
