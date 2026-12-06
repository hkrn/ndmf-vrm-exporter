// SPDX-FileCopyrightText: 2024-present hkrn
// SPDX-License-Identifier: MPL-2.0

// ReSharper disable once CheckNamespace

using com.github.hkrn.nve.runtime;

// ReSharper disable once CheckNamespace
namespace com.github.hkrn.nve.editor
{
    public class UnityConsoleLogger : ILogger
    {
        public void Debug(string message)
        {
            UnityEngine.Debug.Log(message);
        }

        public void Info(string message)
        {
            UnityEngine.Debug.Log(message);
        }

        public void Warning(string message)
        {
            UnityEngine.Debug.LogWarning(message);
        }

        public void Error(string message)
        {
            UnityEngine.Debug.LogError(message);
        }
    }

#if NVE_HAS_UNITY_PIPELINE
    public class PipelineLogger : ILogger
    {
        public PipelineLogger(Unity.Pipeline.Commands.CommandLog logger)
        {
            _logger = logger;
        }

        public void Debug(string message)
        {
            _logger.Debug(message);
        }

        public void Info(string message)
        {
            _logger.Info(message);
        }

        public void Warning(string message)
        {
            _logger.Warning(message);
        }

        public void Error(string message)
        {
            _logger.Error(message);
        }

        private readonly Unity.Pipeline.Commands.CommandLog _logger;
    }
#endif // NVE_HAS_UNITY_PIPELINE
}
