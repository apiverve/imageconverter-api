using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.ImageConverter
{
    /// <summary>
    /// Query options for the Image Converter API
    /// </summary>
    public class ImageConverterQueryOptions
    {
        /// <summary>
        /// Upload an image file to convert (supported formats: HEIC, HEIF, AVIF, WebP, PNG, JPG, GIF, TIFF, BMP, PDF, SVG)
        /// </summary>
        [JsonProperty("image")]
        public string Image { get; set; }

        /// <summary>
        /// Target format
        /// </summary>
        [JsonProperty("outputFormat")]
        public string OutputFormat { get; set; }

        /// <summary>
        /// Output quality (applies to jpg/webp)
        /// </summary>
        [JsonProperty("quality")]
        public int? Quality { get; set; }

        /// <summary>
        /// Maximum width in pixels (maintains aspect ratio). Raster images are only shrunk; SVG input is rendered sharp at up to this size
        /// </summary>
        [JsonProperty("maxWidth")]
        public int? MaxWidth { get; set; }

        /// <summary>
        /// Maximum height in pixels (maintains aspect ratio). Raster images are only shrunk; SVG input is rendered sharp at up to this size
        /// </summary>
        [JsonProperty("maxHeight")]
        public int? MaxHeight { get; set; }
    }
}
