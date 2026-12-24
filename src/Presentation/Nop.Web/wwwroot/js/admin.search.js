var Admin = Admin || {};

Admin.Search = (function () {
    var getText = function (value) {
        var element = document.createElement("span");
        element.innerHTML = value || "";
        return element.textContent || "";
    };

    var appendHighlightedText = function (element, text, query) {
        var matchIndex = text.toLowerCase().indexOf(query.toLowerCase());
        if (matchIndex < 0) {
            element.textContent = text;
            return;
        }

        element.appendChild(document.createTextNode(text.substring(0, matchIndex)));
        var match = document.createElement("mark");
        match.textContent = text.substring(matchIndex, matchIndex + query.length);
        element.appendChild(match);
        element.appendChild(document.createTextNode(text.substring(matchIndex + query.length)));
    };

    var getMatchRate = function (query, item) {
        var searchText = query.toLowerCase();
        if (getText(item.title).toLowerCase().includes(searchText)) {
            return 10;
        }
        if (item.node && String(item.node).toLowerCase().includes(searchText)) {
            return 5;
        }
        if (item.root && String(item.root).toLowerCase().includes(searchText)) {
            return 1;
        }
        return 0;
    };

    var byRateAndTitle = function (a, b) {
        if (a._searchRate !== b._searchRate) {
            return b._searchRate - a._searchRate;
        }
        if (a.title < b.title) {
            return -1;
        }
        if (a.title > b.title) {
            return 1;
        }
        return 0;
    };

    var renderSuggestion = function (element, result, query) {
        var item = result.value;
        var selection = document.createElement("div");
        selection.className = "admin-search-selection";

        var title = document.createElement("h5");
        appendHighlightedText(title, getText(item.title), query);
        selection.appendChild(title);

        var path = item.grandParent ? [item.grandParent, item.parent].join(" > ") : item.parent;
        if (path) {
            var pathElement = document.createElement("p");
            pathElement.textContent = getText(path);
            selection.appendChild(pathElement);
        }

        element.appendChild(selection);
    };

    return {
        init: function () {
            Admin.Navigation.initOnce();

            var input = document.querySelector(".admin-search-box");
            if (!input) {
                return;
            }

            new autoComplete({
                selector: ".admin-search-box",
                threshold: 2,
                data: {
                    src: function (query) {
                        var matches = [];
                        Admin.Navigation.enumerate(function (item) {
                            if (item.link === "#") {
                                return;
                            }

                            var rate = getMatchRate(query, item);
                            if (rate) {
                                matches.push(Object.assign({}, item, {
                                    _searchRate: (Number(item.rate) || 0) + rate
                                }));
                            }
                        });
                        return matches;
                    },
                    filter: function (results) {
                        return results.sort(function (a, b) {
                            return byRateAndTitle(a.value, b.value);
                        });
                    }
                },
                searchEngine: function () {
                    return true;
                },
                resultsList: {
                    maxResults: 10,
                    noResults: true,
                    class: "admin-search-results",
                    element: function (list, data) {
                        if (!data.results.length) {
                            var empty = document.createElement("li");
                            empty.className = "admin-search-empty";
                            empty.textContent = "NO RESULTS";
                            list.appendChild(empty);
                        }
                    }
                },
                resultItem: {
                    class: "admin-search-suggestion",
                    element: function (element, result) {
                        element.textContent = "";
                        renderSuggestion(element, result, input.value);
                    }
                },
                events: {
                    input: {
                        selection: function (event) {
                            var item = event.detail.selection.value;
                            input.value = "";
                            Admin.Navigation.open(item.link);
                        }
                    }
                }
            });
        }
    };
})();
