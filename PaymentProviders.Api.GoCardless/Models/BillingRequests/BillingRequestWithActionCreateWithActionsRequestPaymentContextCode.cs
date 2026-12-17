namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>Specifies the context or scenario in which the payment is being made. Defines whether the payment is for advance/arrears billing, point of sale transactions, ecommerce, or account transfers. This helps banks and payment processors understand the payment scenario and apply appropriate processing rules and risk controls.</summary>
public static class BillingRequestWithActionCreateWithActionsRequestPaymentContextCode
{
    public const string BillingGoodsAndServicesInAdvance = "billing_goods_and_services_in_advance";

    public const string BillingGoodsAndServicesInArrears = "billing_goods_and_services_in_arrears";

    public const string FaceToFacePointOfSale = "face_to_face_point_of_sale";

    public const string EcommerceMerchantInitiatedPayment = "ecommerce_merchant_initiated_payment";

    public const string TransferToSelf = "transfer_to_self";

    public const string TransferToThirdParty = "transfer_to_third_party";
}
