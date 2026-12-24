namespace Formix.Models;

public union Result<T>(T, Error);

public union Result(Success, Error);
