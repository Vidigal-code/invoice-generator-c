# Alcance técnico — Cartera de cobranza

Documento de alcance para un equipo de **7 desarrolladores full stack** responsable de los canales digitales de la empresa de cobranza. Traduce el alcance de negocio en decisiones técnicas, entregas y criterios de aceptación.

## 1. Problema

La cartera de cobranza necesita entrar en los canales digitales. Hoy no existe, para esta cartera, una forma de que el deudor (o el operador) consulte la deuda actualizada, negocie un acuerdo y obtenga el boleto. Sin eso, la negociación depende de atención manual, sin trazabilidad del valor cobrado.

## 2. Solución

Un portal web y una API que cubren el flujo completo:

1. **Calcular la deuda** a partir de las cuotas abiertas del contrato, aplicando las reglas de la cartera.
2. **Generar el acuerdo**: simular condiciones (cuotas, valores, vencimientos), validar según las reglas de la cartera y registrar el acuerdo vinculado al contrato y al cliente.
3. **Emitir boletos** en PDF, uno por cuota del acuerdo, en el estándar FEBRABAN.

La importación de contratos y cuotas está **fuera del alcance**: los datos ya existen en la base de datos. Para demostración, la aplicación crea contratos ficticios.

## 3. Historias de usuario

| # | Como | Quiero | Para |
|---|------|--------|------|
| 1 | deudor | ver mis contratos de la cartera | saber qué puedo negociar |
| 2 | deudor | ver la deuda actualizada, cuota por cuota | entender de dónde viene cada valor |
| 3 | deudor | simular planes de cuotas y fechas | elegir la condición que cabe en mi presupuesto |
| 4 | deudor | formalizar el acuerdo simulado | cerrar la pendencia |
| 5 | deudor | descargar el boleto en PDF y copiar la línea digitable | pagar en mi banco |
| 6 | deudor | consultar mis acuerdos y boletos después | pagar las próximas cuotas |
| 7 | administrador | registrar y ajustar contratos y definir el titular | dar acceso al deudor correcto |
| 8 | administrador | consultar el registro de auditoría | saber quién hizo qué y cuándo |
| 9 | administrador | gestionar usuarios y perfiles | controlar el acceso |
| 10 | área de negocio | cambiar multa, intereses, descuentos y límites sin una nueva versión | reaccionar a cambios de la cartera |

## 4. Requisitos funcionales

### 4.1 Cálculo de la deuda

- Considera solamente las cuotas en situación **abierta**.
- Fórmula por cuota (detallada en *Reglas de negocio*): multa fija + intereses simples prorrateados por día de atraso.
- Devuelve la **memoria de cálculo**: por cuota, principal, días de atraso, multa, intereses y total; y la versión de las reglas utilizada.
- Los totales son siempre la suma de las cuotas redondeadas: lo que el usuario ve es lo que se cobra.

### 4.2 Generación del acuerdo

- Condiciones: cantidad de cuotas y vencimiento de la primera; las demás vencen mensualmente.
- Validaciones de la cartera: límite de cuotas, cuota mínima, ventana para el primer vencimiento, contrato apto y sin acuerdo activo.
- Descuento sobre los cargos por tramo de cuotas.
- La simulación no guarda nada. La formalización **recalcula todo en el servidor**; el cliente nunca envía valores, solo el total que vio, para detectar una simulación desactualizada.
- El acuerdo guarda una fotografía del cálculo (ítems por cuota original, porcentajes, versión de las reglas).

### 4.3 Emisión de boletos

- Un boleto por cuota del acuerdo, con código de barras de 44 posiciones, línea digitable de 47 y código ITF‑25.
- PDF con recibo del pagador y ficha de compensación, que refleja beneficiario, pagador, contrato, acuerdo, cuota, vencimiento y valor.
- El PDF se genera bajo demanda a partir de los datos persistidos, por lo que siempre es coherente con el acuerdo.

## 5. Requisitos no funcionales

| Tema | Decisión |
|------|----------|
| Seguridad | Sesión en cookie `HttpOnly`/`SameSite=Strict`; autenticación obligatoria por defecto; perfiles `User` y `Admin`; el deudor solo ve sus propios contratos (los demás responden 404). |
| Trazabilidad | Registro de auditoría guardado en la misma transacción de la operación; acuerdo con memoria de cálculo inmutable. |
| Consistencia | Una transacción por caso de uso; un índice único impide dos acuerdos activos en el mismo contrato, incluso con solicitudes simultáneas. |
| Configuración | Reglas de la cartera, límites y datos del beneficiario en configuración validada al iniciar; secretos solo en variables de entorno. |
| Errores | Respuestas en el estándar *Problem Details* (RFC 9457); mensajes de negocio en portugués; ningún detalle interno. |
| Rendimiento | Listados paginados (máximo de 100 ítems); consultas de lectura sin seguimiento; límite de solicitudes por cliente. |
| Observabilidad | Logs estructurados (JSON en producción), `traceId` en las respuestas de error, endpoint `/health` con verificación de la base de datos. |
| Calidad | Pruebas unitarias y de integración; análisis estático con advertencias tratadas como error; SonarQube. |

## 6. Decisiones de implementación

- **Backend**: ASP.NET Core en .NET 10 (LTS), un único proyecto de API organizado en `Domain`, `Application`, `Infrastructure` y `Api`.
- **Persistencia**: SQL Server con EF Core y migraciones. Los servicios de aplicación usan el `DbContext` directamente; no hay capa de repositorio, pues solo repetiría lo que EF Core ya ofrece.
- **Dominio puro**: el cálculo de la deuda, el plan del acuerdo y el boleto FEBRABAN son funciones sin dependencia de base de datos ni de HTTP, comprobables de forma aislada.
- **Reglas por cartera**: catálogo `Wallets:<cartera>` en la configuración. Incluir otra cartera es agregar una entrada y un valor en el enum.
- **PDF**: QuestPDF, con el código de barras dibujado como SVG.
- **Frontend**: Angular con componentes *standalone*, servido por nginx, que además reenvía `/api` a la API (mismo origen, sin CORS).
- **Infraestructura**: Docker Compose con SQL Server, API y frontend.

Cola, caché distribuida, almacenamiento de objetos y motor de búsqueda **no son necesarios** para este alcance y quedaron fuera. Deben reevaluarse cuando haya volumen o un requisito que los justifique.

## 7. Decisiones de prueba

- **Unitarias (dominio)**: cálculo de la deuda, plan del acuerdo, división de valores, CPF/CNPJ, código de barras y línea digitable — incluido un boleto público de referencia y el reinicio del factor de vencimiento el 22/02/2025.
- **Integración (API)**: aplicación real sobre base de datos en memoria y reloj fijo, que cubre el flujo completo, validaciones, conflictos, control de acceso y la entrega del PDF.
- Las pruebas verifican el comportamiento a través de las interfaces públicas (HTTP y funciones de dominio), no detalles internos.

## 8. Organización del equipo (7 personas)

Trabajo por **entregas verticales**: cada entrega incluye base de datos, API, pantalla y pruebas de una capacidad, y es demostrable al final.

| Frente | Personas | Responsabilidad |
|--------|----------|-----------------|
| Liderazgo técnico | 1 | Arquitectura, revisión de código, contratos de API, apoyo a los frentes. También desarrolla. |
| Deuda | 2 | Reglas de la cartera, cálculo, memoria de cálculo, pantalla de deuda. |
| Acuerdo | 2 | Simulación, formalización, concurrencia, auditoría, pantallas de negociación e historial. |
| Boleto y plataforma | 2 | Estándar FEBRABAN, PDF, visualización; autenticación, administración, pipeline y entornos. |

Ceremonias: planificación semanal, reunión diaria de 15 minutos, revisión con el área de negocio al final de cada semana. Todo el código entra por *pull request* con revisión de otra persona.

## 9. Entregas

| # | Entrega | Bloqueada por | Criterio de aceptación |
|---|---------|---------------|------------------------|
| 1 | Esqueleto: API, base de datos, login y pipeline | — | El usuario entra al portal; `/health` responde; las pruebas corren en el pipeline. |
| 2 | Contratos de la cartera con control de acceso | 1 | El deudor lista solo sus propios contratos; el administrador ve todos. |
| 3 | Reglas de la cartera y cálculo de la deuda | 2 | La deuda coincide con la planilla de casos acordada con el negocio; memoria de cálculo visible. |
| 4 | Simulación del acuerdo | 3 | Límites y descuentos de la cartera aplicados; las violaciones se explican al usuario. |
| 5 | Formalización del acuerdo | 4 | Acuerdo vinculado al contrato y al cliente; segunda formalización rechazada; evento auditado. |
| 6 | Boleto FEBRABAN (código de barras y línea digitable) | — | Los vectores de referencia coinciden dígito a dígito. |
| 7 | Boleto en PDF y visualización | 5, 6 | El PDF se abre en el portal, con datos del acuerdo y del deudor; línea digitable copiable. |
| 8 | Administración: contratos, usuarios y auditoría | 2 | El administrador registra un contrato, define el titular y consulta el registro. |
| 9 | Endurecimiento: límites de solicitudes, encabezados, logs, SonarQube | 1 | *Quality gate* aprobado; sin vulnerabilidades abiertas. |
| 10 | Homologación y despliegue | 7, 8, 9 | Guion de homologación aprobado por el negocio; despliegue reproducible. |

Las entregas 6, 8 y 9 avanzan en paralelo a las demás.

## 10. Cronograma estimado

Estimación para el equipo de 7, en tres semanas:

| Semana | Entregas |
|--------|----------|
| 1 | Entregas 1, 2, 3 y 6 |
| 2 | Entregas 4, 5, 7 y 8 |
| 3 | Entregas 9 y 10, correcciones de la homologación |

La estimación asume reglas de cartera ya definidas por el negocio y datos de contratos disponibles.

## 11. Fuera del alcance

- Importación de contratos y cuotas.
- Registro del boleto en el banco y archivos de remesa/retorno (CNAB).
- Baja de pagos y conciliación.
- Pix, tarjeta y otras formas de pago.
- Notificaciones por correo electrónico, SMS o WhatsApp.
- Otras carteras (la estructura ya permite incluirlas).

## 12. Riesgos y puntos de atención

| Riesgo | Mitigación |
|--------|------------|
| Que las reglas de la cartera cambien durante el proyecto | Reglas en configuración, con la versión registrada en cada acuerdo. |
| Diferencia de centavos entre pantallas y boletos | Redondeo por cuota y diferencia concentrada en la primera; pruebas que cubren los casos. |
| Dos acuerdos para el mismo contrato | Índice único en la base de datos, además de la validación de aplicación. |
| Boleto fuera del estándar | Vectores de referencia en las pruebas; homologación con el banco antes de registrar boletos reales. |
| Datos ficticios del beneficiario | El banco `999`, la agencia y la cuenta son de demostración y deben cambiarse en la configuración antes del uso real. |

## 13. Definición de terminado

- Criterios de aceptación de la entrega cumplidos y demostrados.
- Pruebas unitarias y de integración aprobadas en el pipeline.
- Compilación sin advertencias; *quality gate* de SonarQube aprobado.
- Sin secretos en el código; configuración documentada.
- Documentación actualizada en portugués, inglés y español.
