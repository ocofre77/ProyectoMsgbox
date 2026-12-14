FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/MsgBox/MsgBox.vbproj src/MsgBox/
COPY src/MsgBox/MsgBox.vb src/MsgBox/
COPY src/MsgBox/AssemblyInfo.vb src/MsgBox/
COPY src/MsgBox/msg.snk src/MsgBox/
COPY test/MsgBoxTest/MsgBoxTest.vbproj test/MsgBoxTest/
COPY test/MsgBoxTest/Default.aspx test/MsgBoxTest/
COPY test/MsgBoxTest/Default.aspx.vb test/MsgBoxTest/
COPY test/MsgBoxTest/Default.aspx.designer.vb test/MsgBoxTest/
COPY test/MsgBoxTest/Web.config test/MsgBoxTest/

RUN dotnet build test/MsgBoxTest/MsgBoxTest.vbproj --configuration Release

FROM mono:6.12.0.182
RUN sed -i \
      -e 's|http://deb.debian.org/debian-security|http://archive.debian.org/debian-security|g' \
      -e 's|http://deb.debian.org/debian|http://archive.debian.org/debian|g' \
      /etc/apt/sources.list \
    && apt-get -o Acquire::Check-Valid-Until=false update \
    && DEBIAN_FRONTEND=noninteractive apt-get install -y --no-install-recommends mono-xsp4 \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /src/test/MsgBoxTest/bin/ /app/bin/
COPY --from=build /src/test/MsgBoxTest/Default.aspx /app/
COPY --from=build /src/test/MsgBoxTest/Web.config /app/

EXPOSE 8080
CMD ["xsp4", "--address=0.0.0.0", "--port=8080", "--root=/app", "--applications=/:.", "--nonstop"]
