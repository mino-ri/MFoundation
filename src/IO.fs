namespace MFoundation

open System.Threading.Tasks

type IO<'T, 'Error> = ValueTask<Result<'T, 'Error>>
