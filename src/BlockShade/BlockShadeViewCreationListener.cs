using System.ComponentModel.Composition;
using BlockShade.Rendering;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace BlockShade
{
    /// <summary>Attaches block shading to every C# editor that opens.</summary>
    [Export(typeof(IWpfTextViewCreationListener))]
    [ContentType("CSharp")]
    [TextViewRole(PredefinedTextViewRoles.Document)]
    internal sealed class BlockShadeViewCreationListener : IWpfTextViewCreationListener
    {
        /// <summary>
        /// The layer the boxes are drawn on: behind the text, and behind selection and find
        /// highlights so those stay visible on top of the shading.
        /// </summary>
        [Export(typeof(AdornmentLayerDefinition))]
        [Name(BlockShadeController.LayerName)]
        [Order(Before = PredefinedAdornmentLayers.TextMarker)]
        [Order(Before = PredefinedAdornmentLayers.Selection)]
        [Order(Before = PredefinedAdornmentLayers.Text)]
#pragma warning disable CS0414 // Read by MEF, not by code.
        private AdornmentLayerDefinition _layerDefinition = null;
#pragma warning restore CS0414

        public void TextViewCreated(IWpfTextView textView)
        {
            textView.Properties.GetOrCreateSingletonProperty(() => new BlockShadeController(textView));
        }
    }
}
