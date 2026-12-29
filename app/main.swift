import UIKit
import WebKit

class VC: UIViewController, WKScriptMessageHandler, WKUIDelegate {
    var web: WKWebView!
    override func viewDidLoad() {
        super.viewDidLoad()
        view.backgroundColor = UIColor(red: 0.07, green: 0.08, blue: 0.09, alpha: 1)
        let cfg = WKWebViewConfiguration()
        let saved = UserDefaults.standard.string(forKey: "db") ?? ""
        let b64 = Data(saved.utf8).base64EncodedString()
        cfg.userContentController.addUserScript(WKUserScript(source: "window.SAVED='\(b64)';", injectionTime: .atDocumentStart, forMainFrameOnly: true))
        cfg.userContentController.add(self, name: "save")
        cfg.userContentController.add(self, name: "share")
        web = WKWebView(frame: .zero, configuration: cfg)
        web.uiDelegate = self
        web.isOpaque = false
        web.backgroundColor = .clear
        web.translatesAutoresizingMaskIntoConstraints = false
        view.addSubview(web)
        let g = view.safeAreaLayoutGuide
        NSLayoutConstraint.activate([
            web.topAnchor.constraint(equalTo: g.topAnchor), web.bottomAnchor.constraint(equalTo: g.bottomAnchor),
            web.leadingAnchor.constraint(equalTo: g.leadingAnchor), web.trailingAnchor.constraint(equalTo: g.trailingAnchor)])
        if let u = Bundle.main.url(forResource: "index", withExtension: "html"),
           let html = try? String(contentsOf: u, encoding: .utf8) {
            web.loadHTMLString(html, baseURL: URL(string: "https://webstudio.local/"))
        }
    }
    override var preferredStatusBarStyle: UIStatusBarStyle { .lightContent }
    func userContentController(_ c: WKUserContentController, didReceive m: WKScriptMessage) {
        guard let text = m.body as? String else { return }
        if m.name == "save" { UserDefaults.standard.set(text, forKey: "db"); return }
        let file = FileManager.default.temporaryDirectory.appendingPathComponent("index.html")
        do { try text.write(to: file, atomically: true, encoding: .utf8) } catch { return }
        let a = UIActivityViewController(activityItems: [file], applicationActivities: nil)
        a.popoverPresentationController?.sourceView = view
        present(a, animated: true)
    }
    func webView(_ w: WKWebView, runJavaScriptAlertPanelWithMessage msg: String, initiatedByFrame f: WKFrameInfo, completionHandler done: @escaping () -> Void) {
        let a = UIAlertController(title: nil, message: msg, preferredStyle: .alert)
        a.addAction(UIAlertAction(title: "OK", style: .default) { _ in done() })
        present(a, animated: true)
    }
    func webView(_ w: WKWebView, runJavaScriptConfirmPanelWithMessage msg: String, initiatedByFrame f: WKFrameInfo, completionHandler done: @escaping (Bool) -> Void) {
        let a = UIAlertController(title: nil, message: msg, preferredStyle: .alert)
        a.addAction(UIAlertAction(title: "Cancel", style: .cancel) { _ in done(false) })
        a.addAction(UIAlertAction(title: "Delete", style: .destructive) { _ in done(true) })
        present(a, animated: true)
    }
}

class AppDelegate: UIResponder, UIApplicationDelegate {
    var window: UIWindow?
    func application(_ a: UIApplication, didFinishLaunchingWithOptions o: [UIApplication.LaunchOptionsKey: Any]?) -> Bool {
        window = UIWindow(frame: UIScreen.main.bounds)
        window?.rootViewController = VC()
        window?.makeKeyAndVisible()
        return true
    }
}
UIApplicationMain(CommandLine.argc, CommandLine.unsafeArgv, nil, NSStringFromClass(AppDelegate.self))
