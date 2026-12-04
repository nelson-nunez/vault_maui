# 001 — Base del proyecto

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: ADR-0001

## Problema y objetivo

Solo existe la plantilla MAUI: no hay dónde escribir lógica comprobable ni tests, y el manifiesto Android incumple la constitución. Se deja la base sobre la que se construyen las demás specs.

## Alcance

**Dentro**
- Proyectos `Vault.Core` y `Vault.Tests`.
- Paquetes `CommunityToolkit.Mvvm` y `sqlite-net-pcl`; inyección de dependencias.
- Servicio de navegación y rutas Shell.
- Retirada de la pantalla de plantilla, identificador de la app y manifiesto Android.

**Fuera de alcance**
- Pantallas funcionales.
- Preferencias, almacenamiento, PIN y base de datos.
- Integración continua y publicación en tiendas.

## Reglas y validaciones

- **RN-01**: `Vault.Core` es una biblioteca `net10.0` sin referencias a MAUI ni a workloads de plataforma.
- **RN-02**: `Vault.Tests` es un proyecto xUnit `net10.0` que referencia `Vault.Core`.
- **RN-03**: las versiones de los paquetes nuevos son estables, fijas y sin vulnerabilidades conocidas, transitivas incluidas.
- **RN-04**: los ViewModels navegan solo a través de `INavigationService`.
- **RN-05**: `ApplicationId` es `com.vaultapp.hidden`.
- **RN-06**: el manifiesto Android de Release no declara `INTERNET` ni `ACCESS_NETWORK_STATE`.
- **RN-07**: los datos de la app Android quedan fuera de las copias automáticas del sistema (`allowBackup="false"`) y de la transferencia entre dispositivos.
- **RN-08**: la app arranca en una única pantalla provisional con el texto «Vault», sin restos de la plantilla.

## Pantallas

- Provisional: título «Vault» (igual en los dos idiomas). Sin acciones ni estados vacío o de error.

## Seguridad y datos

No guarda datos. Aplica la constitución §1 y §6.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado el ensamblado `Vault.Core`, cuando se inspeccionan sus referencias, entonces ninguna empieza por `Microsoft.Maui`. (RN-01)
- [ ] **CA-02** (test): Dada la solución, cuando se ejecuta `dotnet test Vault.Tests/Vault.Tests.csproj`, entonces se ejecuta al menos un test y todos pasan. (RN-02)
- [ ] **CA-03** (test): Dado un ViewModel de prueba y un `INavigationService` falso, cuando ejecuta una navegación, entonces el falso recibe la ruta pedida. (RN-04)
- [ ] **CA-04** (manual, Android y Windows): Dados los proyectos con los paquetes, cuando se ejecuta `dotnet list <proyecto> package --vulnerable --include-transitive` en cada uno, entonces no se informa ninguna vulnerabilidad y las versiones son fijas y estables. (RN-03)
- [ ] **CA-05** (manual, Android y Windows): Dada la solución, cuando se compila para los dos targets, entonces ambas compilaciones terminan sin errores ni advertencias nuevas.
- [ ] **CA-06** (manual, Android y Windows): Dada la app instalada, cuando se abre, entonces muestra solo la pantalla provisional. (RN-08)
- [ ] **CA-07** (manual, Android): Dado un paquete Release, cuando se inspecciona su manifiesto final, entonces el identificador es `com.vaultapp.hidden`, no aparecen los dos permisos de red, `allowBackup` es `false` y la transferencia entre dispositivos está excluida. (RN-05, 06, 07)

## Preguntas abiertas

- Identificador de la app: se propone `com.vaultapp.hidden`. Cambiarlo después de publicar crea una app distinta.

## Riesgos para el plan

- Los builds Debug pueden añadir `INTERNET` automáticamente: comprobar en Release.
- `allowBackup="false"` puede no bastar para la transferencia entre dispositivos en Android 12 o posterior.
