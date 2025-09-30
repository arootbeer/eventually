using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Eventually.Infrastructure.Configuration
{
    public class WritableOptions<T> : IWritableOptions<T> where T : class, new()
    {
        private readonly IHostEnvironment _environment;
        private readonly IOptionsMonitor<T> _options;
        private readonly string _section;
        private readonly string _file;
        private static readonly JsonSerializerOptions JsonSerializerOptions = new() { WriteIndented = true };

        public WritableOptions(
            IHostEnvironment environment,
            IOptionsMonitor<T> options,
            string section,
            string file)
        {
            _environment = environment;
            _options = options;
            _section = section;
            _file = file;
        }

        public T Value => _options.CurrentValue;
        public T Get(string name) => _options.Get(name);

        public void Update(Action<T> applyChanges)
        {
            var fileProvider = _environment.ContentRootFileProvider;
            var fileInfo = fileProvider.GetFileInfo(_file);
            var physicalPath = fileInfo.PhysicalPath;

            var config = JsonSerializer.Deserialize<IDictionary<string, object>>(File.ReadAllText(physicalPath));
            var section = config.TryGetValue(_section, out var value) ? (T) value : Value;

            applyChanges(section);

            config[_section] = section;
            File.WriteAllText(physicalPath, JsonSerializer.Serialize(config, JsonSerializerOptions));
        }
    }
}