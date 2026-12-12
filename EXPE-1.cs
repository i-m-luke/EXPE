INotifier { 
    // ...
    subsribe(handler: (Notification) => void); // Hub se přihlásí k odběru a zprávy zpracovává
}

// Skrze DI služby získaji notifierRegistry 
// Bude iterator?
INotifierRegistry
{
    register(notifier: INotifier);
    
    unregister(notifier: INotifier);
    
    subsribe(handler: (INotifier) => void); // Hub může odebírat později přidané notifiery
    
    unsubscribe(?);
}

NotificationHub(
    INotifierRegistry notifierRegistry,
    INotificationSubscriberRegistry subscriberRegistry) {
// Získá službu registru a přihlásí se k odběru 
// Poté z registru získá již registrované notifiery a přihlásí odběr i k nim: Kontroluje však (podle reference), jestli již odběr nemá (kvůli duplicitě)
// Každou notifikaci z notifieru přepošle subsriberovi
// Použít disposable?
}

// INotificationSubscriberRegistry: Jeho API bude kopírovat API INotifierRegistry 
// Nepojmenovant INotificationReciever a INotificationSender?
// Neni to trochu overkill? Možná by nemuselo být INotifierRegistry, ale služba pro Posílání zpráv ... Ta služba by pak řešila vše (jak zprávu zpracovat, kam ji poslat ..m)
// ReceiverRegistry asi ale opodstatnění má ...