// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using BenchmarkDotNet.Running;

BenchmarkSwitcher.FromAssembly(typeof(Tickwire.Benchmarks.CodecBenchmarks).Assembly).Run(args);
