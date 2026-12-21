using System;
using System.Runtime.InteropServices;
using System.Threading;
using BlockShade.Options;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell;
using Task = System.Threading.Tasks.Task;

namespace BlockShade
{
    /// <summary>
    /// The package only exists to host the Tools &gt; Options page and to load the saved settings
    /// at startup. The shading itself lives in MEF components (see <see cref="BlockShadeViewCreationListener"/>).
    /// </summary>
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [Guid(PackageGuidString)]
    [ProvideOptionPage(typeof(OptionsPage), "BlockShade", "General", 0, 0, true)]
    [ProvideAutoLoad(VSConstants.UICONTEXT.ShellInitialized_string, PackageAutoLoadFlags.BackgroundLoad)]
    public sealed class BlockShadePackage : AsyncPackage
    {
        public const string PackageGuidString = "253e8799-f3a3-4ebb-b25c-c6d6fe8e7041";

        protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            await JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);

            // Creating the page loads the saved values, which publishes them to open editors.
            var page = (OptionsPage)GetDialogPage(typeof(OptionsPage));
            page.Publish();
        }
    }
}
