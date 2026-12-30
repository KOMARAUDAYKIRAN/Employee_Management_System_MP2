#!/bin/sh
set -eu
mkdir -p public
cp frontend/ui.* demo/local.js public/
sed 's|href="/ui.css"|href="./ui.css"|;s|<script defer src="/ui.js"|<script defer src="./local.js"></script><script defer src="./ui.js"|;s|href="/swagger"|href="https://github.com/KOMARAUDAYKIRAN/Employee_Management_System_MP2/tree/live"|;s|API docs|.NET source|;s|<title>Roster|<title>Browser demo · Roster|' frontend/index.html >public/index.html
touch public/.nojekyll
