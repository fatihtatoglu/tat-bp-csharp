# Backlog

## Package Layout

- [ ] Kütüphane yapısı `SharedKernel`, `Domain`, `Application`, `Infrastructure` ve `AspNetCore` ekseninde yeniden düzenlensin.
- [ ] Mevcut `Tat.Boilerplate.Common` kapsamı küçültülüp alan bazlı paket stratejisi netleştirilsin.
- [ ] Hedef paket yapısı dokümante edilsin:
  - `Tat.Boilerplate.SharedKernel`
  - `Tat.Boilerplate.Domain`
  - `Tat.Boilerplate.Application`
  - `Tat.Boilerplate.Infrastructure`
  - `Tat.Boilerplate.AspNetCore`
- [ ] Contract ve abstraction ile concrete implementation ayrımı package bazında net kural haline getirilsin.

## SharedKernel

- [ ] En küçük ortak çekirdek belirlenip sadece yüksek stabiliteye sahip yapılar burada bırakılsın.
- [ ] Aday yapılar gözden geçirilsin:
  - `Result`
  - `Error`
  - Guard yardımcıları
  - Ortak pagination modelleri
- [ ] `SharedKernel` içine domain dışı framework veya provider bağımlılığı alınmaması kuralı yazılsın.
- [ ] `SharedKernel` kapsamını büyütmemek için contribution guideline yazılsın.

## Domain

- [ ] `Domain` paketi için temel yapı taşları planlansın.
- [ ] Aday yapılar backlog'a alınsın:
  - `Entity`
  - `ValueObject`
  - `AggregateRoot`
  - `DomainEvent`
  - `BusinessRule`
  - `Specification`
- [ ] Audit için `DomainEvent` yapısının yeterli olup olmadığı burada değerlendirilip karar verilsin.
- [ ] Gerekirse domain event ve audit event ayrımı netleştirilsin.
- [ ] İleri aşamada eklenecek ortak domain yapılarına yer açılsın:
  - identifier tipleri
  - ortak value object örnekleri
  - base aggregate davranışları

## Application

- [ ] Application katmanında use-case orchestration ve contract odaklı yapılandırma tamamlanasın.
- [ ] `Application/Messaging` mevcut yapısı `Internal` ve `Integration` olarak ayrıştırılsın.
- [ ] `Application/Caching` altına cache abstraction'ları eklensin.
- [ ] `Application/Observability` altına context propagation abstraction'ları eklensin.
- [ ] `Application/Configuration` altına options ve configuration contract'ları yerleştirilsin.
- [ ] `Application/Pagination` altına pagination contract ve modelleri yerleştirilsin.
- [ ] `IUnitOfWork`, `IDbConnectionFactory` ve benzeri contract'ların Application altında kalıp kalmayacağı mimari karar olarak yazılsın.

## Caching

- [ ] `ICache` tanimlansin.
- [ ] `CacheEntryOptions` modeli eklensin.
- [ ] Gerekirse `ICacheKeyBuilder` veya `ICacheKey` yapisi tasarlansin.
- [ ] Gerekirse invalidation için `ICacheInvalidator` abstraction'i eklensin.
- [ ] Cache contract’larının Application altında, concrete cache implementasyonlarının Infrastructure veya ayrı package altında olması standardize edilsin.

## Messaging And Queue

- [ ] `Application/Messaging/Integration` altına queue ve event abstraction'ları eklensin.
- [ ] `IMessagePublisher` tanimlansin.
- [ ] `IMessageConsumer<TMessage>` tanimlansin.
- [ ] `MessageEnvelope` modeli eklensin.
- [ ] `MessageHeaders` veya `MessageContext` modeli eklensin.
- [ ] `IMessageSerializer` abstraction'i gerekip gerekmedigi netlestirilsin.
- [ ] SQS, RabbitMQ, Service Bus gibi provider implementasyonlari için ayrı package veya Infrastructure stratejisi belirlensin.

## Context Propagation

- [ ] Correlation ve execution context propagation için ortak abstraction'lar eklensin.
- [ ] `ICorrelationContext` tanimlansin.
- [ ] `IExecutionContextAccessor` veya `IRequestContextAccessor` tanimlansin.
- [ ] `IUserContext` tanimlansin.
- [ ] Queue, background process ve async boundary geçişlerinde context taşıma stratejisi netleştirilsin.
- [ ] Message header, logging scope ve tracing context entegrasyon noktalarını açıklayan dokümantasyon yazılsın.

## Audit

- [ ] Audit için ortak tasarım kararı alınsın.
- [ ] `DomainEvent` yapısının audit için yeterli olup olmadığı değerlendirilsin.
- [ ] Yeterli değilse ayrı `IAuditEvent`, `IAuditLogger` veya `AuditEntry` modeli tasarlansın.
- [ ] `IUserContext` üzerinden işlemi yapan kullanıcı bilgisinin audit kaydına nasıl taşınacağı netleştirilsin.
- [ ] Audit verisinin minimum alanları belirlensin:
  - Actor
  - Action
  - Entity name
  - Entity id
  - Timestamp
  - Correlation id
  - Metadata

## Pagination

- [ ] Ortak pagination modelleri eklensin.
- [ ] `PaginationRequest` modeli tanimlansin.
- [ ] `PagedResult<T>` modeli tanimlansin.
- [ ] Sayfalama için standart alanlar netleştirilsin:
  - Page
  - PageSize
  - TotalCount
  - TotalPages
  - Items
- [ ] Gerekirse sorting ve filtering ile uyumlu genişleyebilir bir tasarım yapılsın.
- [ ] Pagination modellerinin `SharedKernel` mi yoksa `Application` mı altında duracağı karar altına alınsın.

## Configuration

- [ ] Ortak configuration strategy belirlenip dokümante edilsin.
- [ ] `IOptions<T>` tabanli options modelleri için temel prensipler tanimlansin.
- [ ] `IValidateOptions<T>` kullanım standardı netleştirilsin.
- [ ] Caching, messaging ve observability tarafları için options modelleri backlog'a alınsın:
  - Cache options
  - Queue options
  - Telemetry options
- [ ] Options contract’larının Application altında, binding ve provider konfigürasyonlarının Infrastructure veya AspNetCore altında olması kuralı yazılsın.

## Infrastructure

- [ ] Database, queue, cache ve telemetry implementasyonları için Infrastructure sınırları tanımlansın.
- [ ] `UnitOfWork`, `Repository` ve concrete persistence implementasyonlarının Infrastructure altında tutulması standardize edilsin.
- [ ] Provider-specific adapter’lar için ayrı paket mi yoksa tek Infrastructure projesi mi kullanılacağına karar verilsin.
- [ ] Logging, telemetry ve external system entegrasyonları için concrete adapter stratejisi belirlensin.

## AspNetCore

- [ ] Middleware ve ASP.NET Core bağımlı yapılar ayrı pakette konumlandırılsın.
- [ ] Olası ortak middleware backlog'a alınsın:
  - Exception handling
  - Correlation id propagation
  - Request logging
  - User context resolution
  - Audit enrichment
  - Telemetry enrichment
- [ ] ASP.NET Core extension method yapıları için ortak naming ve registration standardı belirlenip yazılsın.
- [ ] `Tat.Boilerplate.AspNetCore` paketinin kapsamı netleştirilsin.

## Cross-Cutting Notes

- [ ] Tüm yeni abstraction'lar için minimum unit test beklentisi tanimlansin.
- [ ] `CancellationToken` forwarding kurallari ortak guideline olarak yazılsın.
- [ ] Logging, tracing, telemetry ve messaging alanlarında context propagation ortak kural haline getirilsin.
- [ ] Contract naming, implementation naming ve namespace yerleşim kuralları dokümante edilsin.
- [ ] Paket bölünmesi sonrası dependency direction kuralları yazılsın:
  - `SharedKernel` en altta
  - `Domain` sadece `SharedKernel`a bağlı
  - `Application` `SharedKernel` ve `Domain`a bağlı
  - `Infrastructure` `Application`a bağlı
  - `AspNetCore` `Application` ve `Infrastructure` ile entegre olur
