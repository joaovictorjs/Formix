using System;

namespace Formix.Models;

public record Error(string Message, Exception? Exception = null);
