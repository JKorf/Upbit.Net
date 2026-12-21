using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Upbit.Net.Interfaces.Clients.SpotApi;
using Upbit.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Converters.MessageParsing;
using System.Net.Http.Headers;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using Upbit.Net.Clients.MessageHandlers;

namespace Upbit.Net.Clients.SpotApi
{
    /// <inheritdoc cref="IUpbitRestClientSpotApi" />
    internal partial class UpbitRestClientSpotApi : RestApiClient<UpbitEnvironment>, IUpbitRestClientSpotApi
    {
        #region fields 
        private readonly Lazy<UpbitRestClientSpotSharedApi> _sharedApi;

        protected override ErrorMapping ErrorMapping => UpbitErrors.Errors;
        protected override IRestMessageHandler MessageHandler { get; } = new UpbitRestMessageHandler(UpbitErrors.Errors);
        public new UpbitRestOptions ClientOptions => (UpbitRestOptions)base.ClientOptions;
        #endregion

        #region Api clients
        /// <inheritdoc />
        public IUpbitRestClientSpotApiExchangeData ExchangeData { get; }
        /// <inheritdoc />
        public string ExchangeName => "Upbit";
        #endregion

        #region constructor/destructor
        internal UpbitRestClientSpotApi(UpbitRestClient baseClient, ILoggerFactory? loggerFactory, HttpClient? httpClient, UpbitRestOptions options)
            : base(loggerFactory, UpbitExchange.ExchangeName, httpClient, options.Environment.RestClientAddress, options, options.SpotOptions)
        {
            // The Upbit Indonesia CloudFront edge rejects requests without a User-Agent with an HTML 403 page.
            StandardRequestHeaders = new Dictionary<string, string>
            {
                { "User-Agent", "CryptoExchange.Net/" + baseClient.CryptoExchangeLibVersion }
            };

            ExchangeData = new UpbitRestClientSpotApiExchangeData(_logger, this);

            _sharedApi = new(() => new UpbitRestClientSpotSharedApi(this));
        }
        #endregion

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(UpbitExchange._serializerContext);

        internal async Task<HttpResult<T>> SendAsync<T>(RequestDefinition definition, Parameters? parameters, CancellationToken cancellationToken, int? weight = null) where T : class
        {
            var result = await base.SendAsync<T>(definition, parameters, cancellationToken, null, weight).ConfigureAwait(false);
            return result;
        }

        /// <inheritdoc />
        protected override Task<HttpResult<DateTime>> GetServerTimestampAsync()
            => throw new NotImplementedException();

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null) 
            => UpbitExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);

        /// <inheritdoc />
        public IUpbitRestClientSpotApiShared SharedClient => _sharedApi.Value;
        /// <inheritdoc />
        public IUpbitRestClientSpotSharedApi SharedApi => _sharedApi.Value;

    }
}
