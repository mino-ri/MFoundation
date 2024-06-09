namespace MFoundation

open System
open System.Reflection
open System.Runtime.CompilerServices
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting

[<AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)>]
type InjectionAttribute(interfaceType: Type, priority: uint) =
    inherit Attribute()

    new(interfaceType: Type) = InjectionAttribute(interfaceType, 0u)

    member _.InterfaceType = interfaceType

    member _.Priority = priority

[<AllowNullLiteral>]
[<AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)>]
type SingltonAttribute() =
    inherit Attribute()


[<AbstractClass; Sealed; Extension>]
type DependenlyInjectionExtensions =

    [<Extension>]
    static member AddTransfer(serviceCollection: IServiceCollection, serviceType: Type, implementationType: Type) =
        ignore <| serviceCollection.AddSingleton(serviceType, (fun s -> s.GetService(implementationType)))

    [<Extension>]
    static member RegisterDependencyInjections(builder: IHostBuilder, maxPriority: uint, [<ParamArray>] assemblies: Assembly[]) =
        builder.ConfigureServices(fun _ serviceCollection ->
            for assembly in assemblies do
                for t in assembly.GetTypes() do
                    if isNull (t.GetCustomAttribute<SingltonAttribute>()) then
                        for attr in t.GetCustomAttributes<InjectionAttribute>() do
                            if attr.Priority <= maxPriority then
                                ignore <| serviceCollection.AddTransient(attr.InterfaceType, t)
                    else
                        let attrs =
                            t.GetCustomAttributes<InjectionAttribute>()
                            |> Seq.filter (fun attr -> attr.Priority <= maxPriority)
                            |> Seq.toArray
                        match attrs with
                        | [||] -> ignore <| serviceCollection.AddSingleton(t)
                        | [| attr |] -> ignore <| serviceCollection.AddSingleton(attr.InterfaceType, t)
                        | attrs ->
                            ignore <| serviceCollection.AddSingleton(t)
                            for attr in attrs do
                                serviceCollection.AddTransfer(attr.InterfaceType, t)
        )

    [<Extension>]
    static member RegisterDependencyInjections(builder: IHostBuilder, [<ParamArray>] assemblies: Assembly[]) =
        builder.RegisterDependencyInjections(0u, assemblies)
