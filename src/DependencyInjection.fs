namespace MFoundation

open System
open System.Collections.Generic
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


type InjectionNotAssignableException(interfaceType: Type, concreteType: Type) =
    inherit Exception($"具象型がインターフェイス型に代入できません。 interfaceType: {interfaceType.FullName}, concreteType: {concreteType.FullName}")
    member _.InterfaceType = interfaceType
    member _.ConcreteType = concreteType

type AmbiguousInjectionException(interfaceType: Type, concreteType1: Type, concreteType2: Type) =
    inherit
        Exception(
            $"同じインターフェイス型に対して同じ優先度の具象型が複数設定されています。 interfaceType: {interfaceType.FullName}, concreteType1: {concreteType1.FullName}, concreteType2: {concreteType2.FullName}"
        )
    member _.InterfaceType = interfaceType
    member _.ConcreteType1 = concreteType1
    member _.ConcreteType2 = concreteType2


[<AbstractClass; Sealed; Extension>]
type DependenlyInjectionExtensions =

    [<Extension>]
    static member AddTransfer(serviceCollection: IServiceCollection, serviceType: Type, implementationType: Type) =
        ignore <| serviceCollection.AddSingleton(serviceType, (fun s -> s.GetService(implementationType)))

    [<Extension>]
    static member RegisterDependencyInjections(builder: IHostBuilder, maxPriority: uint, [<ParamArray>] assemblies: Assembly[]) =
        builder.ConfigureServices(fun _ serviceCollection ->
            let types = Dictionary()
            for assembly in assemblies do
                for t in assembly.GetTypes() do
                    for injection in t.GetCustomAttributes<InjectionAttribute>() do
                        if injection.Priority <= maxPriority then
                            let isSingleton = not (isNull (t.GetCustomAttribute<SingltonAttribute>()))
                            let exist, struct (existType, existPriority, _) = types.TryGetValue(injection.InterfaceType)
                            if not exist || existPriority < injection.Priority then
                                types[injection.InterfaceType] <- struct (t, injection.Priority, isSingleton)
                            elif existPriority = injection.Priority then
                                raise (AmbiguousInjectionException(injection.InterfaceType, existType, t))
            let singletonTypes = types.Values |> Seq.filter Tuple.v3of3 |> Seq.map Tuple.v1of3 |> Seq.distinct
            for t in singletonTypes do
                ignore <| serviceCollection.AddSingleton(t)
            for KeyValue(interfaceType, struct (concreteType, _, isSingleton)) in types do
                if not (interfaceType.IsAssignableFrom(concreteType)) then
                    raise (InjectionNotAssignableException(interfaceType, concreteType))
                if isSingleton then
                    serviceCollection.AddTransfer(interfaceType, concreteType)
                else
                    ignore <| serviceCollection.AddTransient(interfaceType, concreteType)
        )

    [<Extension>]
    static member RegisterDependencyInjections(builder: IHostBuilder, [<ParamArray>] assemblies: Assembly[]) =
        builder.RegisterDependencyInjections(0u, assemblies)
