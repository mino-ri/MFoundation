module MFoundation.Test.GenericHost

open System
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Testexp
open MFoundation

type IInterface1 =
    abstract member Method1: unit -> int

type IInterface2 =
    abstract member Method2: unit -> int

type IInterface3 =
    abstract member Method1: unit -> int

type IInterface4 =
    abstract member Method2: unit -> int

[<Singlton; Injection(typeof<IInterface1>); Injection(typeof<IInterface2>)>]
type Concrete() =
    interface IInterface1 with
        member _.Method1() = 1

    interface IInterface2 with
        member _.Method2() = 1

[<Injection(typeof<IInterface3>); Injection(typeof<IInterface4>)>]
type Concrete2() =
    interface IInterface3 with
        member _.Method1() = 1

    interface IInterface4 with
        member _.Method2() = 1

[<Fact>]
let singleton () =
    let testFunc () =
        let host =
            Host
                .CreateDefaultBuilder()
                .ConfigureServices(fun serviceCollection ->
                    ignore <| serviceCollection.AddSingleton<Concrete, Concrete>()
                    ignore
                    <| serviceCollection.AddSingleton<IInterface1>(fun (provider: IServiceProvider) ->
                        provider.GetService<Concrete>() :> IInterface1
                    )
                    ignore
                    <| serviceCollection.AddSingleton<IInterface2>(fun (provider: IServiceProvider) ->
                        provider.GetService<Concrete>() :> IInterface2
                    )
                )
                .Build()
        let s1 = host.Services.GetService<IInterface1>()
        let s2 = host.Services.GetService<IInterface2>()
        box s1 = box s2
    test testFunc () ==> Assert.isTrue

[<Fact>]
let injection () =
    let testFunc () =
        let host = Host.CreateDefaultBuilder().RegisterDependencyInjections(typeof<Concrete2>.Assembly).Build()
        host.Services.GetService<IInterface1>(),
        host.Services.GetService<IInterface2>(),
        host.Services.GetService<IInterface3>(),
        host.Services.GetService<IInterface4>()
    testing {
        let! s1, s2, s3, s4 = test testFunc ()
        Assert.equal (box s1) (box s2)
        Assert.notEqual (box s3) (box s4)
        Assert.isTypeOf<Concrete2, _> s3
        Assert.isTypeOf<Concrete2, _> s4
    }
