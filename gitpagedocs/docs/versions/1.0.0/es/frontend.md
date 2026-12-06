# Frontend

Portal en Angular 21 con componentes *standalone* y Angular Material. En producción lo sirve nginx, que además reenvía `/api` a la API.

La interfaz del portal está en portugués; los nombres de botones y pantallas se citan tal como aparecen.

## Pantallas

| Ruta | Acceso | Contenido |
|------|--------|-----------|
| `/` | público | Presentación del portal |
| `/login`, `/register` | visitante | Ingreso y registro |
| `/dashboard` | autenticado | Flujo de la cartera: contratos, deuda, negociación, acuerdo y boletos |
| `/admin` | `Admin` | Contratos, usuarios y auditoría |

### Panel de la cartera

1. **Contratos**: número, cartera, deudor y situación; los contratos activos tienen la acción **Calcular dívida**.
2. **Deuda actualizada**: principal, multa, intereses y total; reglas aplicadas (fecha de referencia, porcentajes, versión); memoria de cálculo por cuota.
3. **Negociación**: cantidad de cuotas, con el descuento del tramo, y primer vencimiento limitado a la ventana de la cartera. **Simular** muestra descuento, total y cronograma.
4. **Formalizar acordo**: envía las condiciones y el total simulado. La respuesta muestra el acuerdo con sus boletos.
5. **Boletos**: línea digitable con botón de copia y **Ver boleto**, que abre el PDF en la página, con opciones de descargar y abrir en una nueva pestaña.
6. **Histórico de acordos**: reabre cualquier acuerdo con la memoria de cálculo y los boletos.

### Administración

- **Contratos**: búsqueda, registro con cuotas y primer vencimiento, edición de número, deudor, documento y titular, cancelación e historial.
- **Usuarios**: búsqueda, edición de perfil y situación, restablecimiento de contraseña.
- **Auditoría**: registro paginado, con filtro por acción y entidad.

## Estructura

```text
src/app/
  core/
    constants/     base de la API, etiquetas en portugués
    models/        tipos que reflejan las respuestas de la API
    http/          mensaje de error a partir de Problem Details
    services/      autenticación, sesión, contratos, acuerdos, administración, tema
    interceptors/  sesión expirada (401) vuelve al login
    guards/        autenticado, administrador, visitante
    datetime/      fechas en pt-BR
    i18n/          textos del paginador
    validation/    contraseña fuerte
  features/
    home/ auth/
    dashboard/     lista de contratos, deuda, memoria de cálculo, negociación,
                   acuerdo, historial, visor de boleto
    admin/         contratos, usuarios, auditoría, diálogos
  shared/          layout, barra de navegación, pie de página, diálogo
src/tests/         pruebas unitarias y de integración
```

## Decisiones

- **Sin token en el navegador.** La sesión está en una cookie `HttpOnly`; el portal guarda solo nombre y perfil para armar la interfaz. Si la cookie expira, la primera respuesta 401 limpia ese estado y lleva al login.
- **Mismo origen.** Las llamadas usan la ruta relativa `/api`. En desarrollo, `proxy.conf.json` reenvía a la API local; en producción, nginx.
- **Los valores vienen del servidor.** El portal no calcula deuda ni cuotas: muestra lo que la API devuelve.
- **Errores.** Los mensajes mostrados vienen del campo `detail` de la respuesta o del primer error de validación.
- **PDF.** El boleto se descarga como *blob* y se muestra en un `iframe`.

## Ejecutar

```bash
cd frontend
npm ci
npm start      # http://localhost:4200
```

La API debe estar en `http://localhost:5283`.

## Probar

```bash
npm test -- --watch=false --browsers=ChromeHeadless
```

Las pruebas cubren el mensaje de error, el interceptor de sesión, el servicio de autenticación, los guards, el login y el flujo del panel (deuda → simulación → formalización).

## Contenedor

El `Dockerfile` instala las dependencias con `npm ci`, genera el paquete de producción y lo entrega con nginx. El `nginx-frontend.conf` define el retorno a `index.html`, el reenvío de `/api` y los encabezados de seguridad, incluida la política de contenido.

> Angular 22 exige Node.js 22.22 o superior; el proyecto está en Angular 21, compatible con Node.js 22.
